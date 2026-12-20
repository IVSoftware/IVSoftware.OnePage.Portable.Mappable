using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Mappable.Staged;
using IVSoftware.OnePage.Portable.Mappable.Util;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable
{
    /// <summary>
    /// Owns the canonical OnePage model, event routing, and process-lifetime state.
    /// </summary>
    [Agent(AgentGuidance.ExplicitlyNotApproved)]
    public static partial class Framework
    {
        /// <summary>
        /// Connects the canonical model and process-lifetime binding hooks once.
        /// </summary>
        static Framework()
        {
            _model.Changing += OnXObjectChanging;
            _model.Changed += OnXObjectChanged;
            RegisterEventHandler((typeof(PreviewTypeEventArgs), OnPreviewType));
            XBoundAttribute.ObjectBound += OnObjectBound;
            XBoundAttribute.BoundObjectChanged += OnBoundObjectChanged;
        }

        /// <summary>
        /// Normalizes newly bound lookups and arbitrates the binding XOP's identity.
        /// </summary>
        private static void OnObjectBound(object? sender, ObjectBoundEventArgs e)
        {
            // Ensure specific OP concrete Collections.OPDualKeyLookupImpl() type.
            if (e.BoundObject is XBoundAttribute xba)
            {
                using (ModelChangeAuthorityHost.RequestAuthority(ModelChangeAuthority.ObjectBound))
                {
                    if (ModelChangeAuthorityHost.Authority == ModelChangeAuthority.ObjectBound)
                    {
                        // TODO Next XBoundObject have IDualKeyLookup expose Keys + EnumKeys
                        if (xba.Tag is DualKeyLookup unk)
                        {
                            if (unk is not Collections.OPDualKeyLookupImpl)
                            {
                                var replacement = new Collections.OPDualKeyLookupImpl();
                                foreach (var key in unk.EnumKeys) replacement[key] = unk[key];
                                xba.Tag = replacement;
                            }
                        }

                        if (xba.Tag is IOnePageMappable && sender is XElement xel)
                        {
                            var dkl = xel.AncestorOfType<IOnePageDualKeyLookup>();
                            if (xel.CanUpgradeOPID(out var opid, dkl).ToBoolean(out CanUpgradeOPIDResult result))
                            {
                                xel.ExecuteUpgradeOPID(opid!, dkl);
                            }
                            else
                            {

                                switch (result)
                                {
                                    case CanUpgradeOPIDResult.MappableNotFound:
                                        xel.ThrowHard<NullReferenceException>(
                                            "Expecting OPID is present on node.");
                                        break;

                                    case CanUpgradeOPIDResult.AlreadyCurrent:
                                        break;

                                    case CanUpgradeOPIDResult.ConflictingDeclarations:
                                        // Already reported by CanUpgradeOPID.
                                        break;

                                    default:
                                        xel.ThrowSoft<InvalidOperationException>(
                                            $"Unexpected OPID upgrade result: {result}.");
                                        break;
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Receives Tag changes without entering an active identity reconciliation.
        /// </summary>
        private static void OnBoundObjectChanged(object? sender, ObjectBoundEventArgs e)
        {
            if (e.BoundObject is IOnePageMappable opm)
            {
                using (ModelChangeAuthorityHost.RequestAuthority(ModelChangeAuthority.BoundObjectChanged))
                {
                    if (ModelChangeAuthorityHost.Authority == ModelChangeAuthority.BoundObjectChanged)
                    {
                        if (opm.XOP.ToOPID() is null)
                        {
                            opm.XOP.SetBoundOPID(opm.OnePageId);
                        }
                        else
                        {
                            // Arbitration wiring awaits the canonical-XOP participant decision.
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Retains the canonical root for the application process lifetime.
        /// </summary>
        public static XElement Model => _model;

        private static readonly XElement _model = new(nameof(StdOnePageXElementName.model));

        #region G E N E S I S

        /// <summary>
        /// Retains suspension tokens shared by framework helpers and model callbacks.
        /// </summary>
        internal static AuthorityEpochProvider<ModelChangeAuthority> ModelChangeAuthorityHost { get; } = new();

        /// <summary>
        /// Holds former parents by XML object until the change is handled or the watchdog expires.
        /// </summary>
        private static readonly XObjectRemovedEventDictionary _dictRemovedEvents = new();

        /// <summary>
        /// Captures an XML object's parent before removal detaches it from the model.
        /// </summary>
        private static void OnXObjectChanging(object? sender, XObjectChangeEventArgs e)
        {
            if (ModelChangeAuthorityHost.IsZero())
            {
                switch (e.ObjectChange)
                {
                    case XObjectChange.Remove:
                        switch (sender)
                        {
                            case XElement xel when xel.Parent is { } parent:
                                _dictRemovedEvents[xel] = new XObjectRemovedEventArgs(parent);
                                break;
                            case XBoundAttribute xba:
                                _dictRemovedEvents[xba] = new XObjectRemovedEventArgs(xba.Parent);
                                break;
                            case XAttribute xattr:
                                _dictRemovedEvents[xattr] = new XObjectRemovedEventArgs(xattr.Parent);
                                break;
                        }
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Dispatches canonical model changes to the existing OnePage lifecycle hooks.
        /// </summary>
        /// <remarks>
        /// Framework.Model exposes the canonical standard XElement.
        /// Its Changed and Changing events carry framework membership and binding notifications.
        /// </remarks>
        private static void OnXObjectChanged(object? sender, XObjectChangeEventArgs e)
        {
            if (ModelChangeAuthorityHost.IsZero())
            {
                switch (sender)
                {
                    case XElement xel:
                        OnXElementChanged(xel, e);
                        break;
                    case XBoundAttribute xba:
                        OnXBoundAttributeChanged(xba, e);
                        _dictRemovedEvents.Remove(xba);
                        break;
                    case XAttribute xattr:
                        OnXAttributeChanged(xattr, e);
                        _dictRemovedEvents.Remove(xattr);
                        break;
                }
            }
        }

        /// <summary>
        /// Broadcasts model membership changes for mapped XOPs in the affected subtree.
        /// </summary>
        /// <remarks>
        /// Each affected XOP is the sender of its own notification.
        /// Removal notifications share the former parent captured for the subtree root.
        /// A handled framework exception allows removal to be reported without that parent.
        /// </remarks>
        [Agent(AgentGuidance.ExplicitlyNotApproved)]
        private static void OnXElementChanged(XElement xel, XObjectChangeEventArgs e)
        {
            XObjectChangeEventArgs eventArgs = e;
            switch (e.ObjectChange)
            {
                case XObjectChange.Add:
                    // Genesis Index:
                    IOnePageDualKeyLookup? dkl;
                    if ((dkl = xel.To<IOnePageDualKeyLookup>()) is not null)
                    {
                        // GABRIEL: This will be an ancestor check for Brisk Dictionary
                    }
                    else
                    {
                        dkl = xel.AncestorOfType<IOnePageDualKeyLookup>();
                        if (xel.CanUpgradeOPID(out var opid, dkl).ToBoolean(out CanUpgradeOPIDResult result))
                        {
                            xel.ExecuteUpgradeOPID(opid!, dkl);
                        }
                        else
                        {
                            if (opid is null)
                            {
                                xel.ThrowHard<NullReferenceException>("Expecting OPID is present on node.");
                            }
                        }
                    }
                    
                    break;
                case XObjectChange.Remove:
                    if (_dictRemovedEvents.TryTake(xel, out var removed) && removed is not null)
                    {
                        eventArgs = removed;
                    }
                    else
                    {
                        var ex = xel.ThrowHard<NullReferenceException>(
                            "The former parent captured in Changing is unavailable in Changed. The removal watchdog may have expired.");
                        if (!ex.Handled)
                        {
                            return;
                        }
                    }
                    break;
                default:
                    return;
            }

            // Snapshot the affected XOPs before subscribers can change the subtree.
            var affectedXops = xel.DescendantsAndSelf()
                .Where(node => node.Attributes().OfType<XBoundAttribute>()
                    .Any(attribute => attribute.Tag is IOnePageMappable))
                .ToArray();

            foreach (var xop in affectedXops)
            {
                RaiseEvent(xop.AsFrameworkEventSender((Enum)FrameworkEvent.XElementChanged), eventArgs);
            }
        }

        /// <summary>
        /// Receives XML changes scoped to a bound attribute.
        /// </summary>
        /// <remarks>
        /// Reserved for framework behavior on bound-attribute changes.
        /// Callers can observe object binding through XBoundAttribute.ObjectBound.
        /// </remarks>
        [Agent(AgentGuidance.ExplicitlyNotApproved)]
        private static void OnXBoundAttributeChanged(XBoundAttribute xba, XObjectChangeEventArgs e)
        {
            switch (e.ObjectChange)
            {
                case XObjectChange.Add when xba.Parent is not null:
                    // Genesis Arbitration and DKL:
                    // The node may have an opid, but that won't cause change or be changed
                    var dkl = xba.Parent.AncestorOfType<IOnePageDualKeyLookup>();
                    if (xba.Parent.CanUpgradeOPID(out var opidBest, dkl).ToBoolean(out CanUpgradeOPIDResult result))
                    {
                        xba.Parent.ExecuteUpgradeOPID(opidBest!, dkl);
                    }
                    else
                    {
                        switch (result)
                        {
                            case CanUpgradeOPIDResult.MappableNotFound:
                                // A bound object is not necessarily a mappable.
                                if (xba.Tag is IOnePageMappable)
                                {
                                    xba.Parent.ThrowHard<NullReferenceException>(
                                        "Expecting OPID is present on node.");
                                }
                                break;

                            case CanUpgradeOPIDResult.ConflictingDeclarations:
                                // Already reported by CanUpgradeOPID.
                                break;

                            case CanUpgradeOPIDResult.AlreadyCurrent:
                                break;

                            case CanUpgradeOPIDResult.UpgradeAvailable:
                                break;

                            case CanUpgradeOPIDResult.LookupEntryMissing:
                                break;

                            case CanUpgradeOPIDResult.LookupEntryStale:
                                break;

                            default:
                                break;
                        }
                    }
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Receives XML changes scoped to an ordinary attribute.
        /// </summary>
        /// <remarks>
        /// Reserved for framework behavior on ordinary attribute changes.
        /// The dispatcher routes bound attributes through OnXBoundAttributeChanged.
        /// </remarks>
        private static void OnXAttributeChanged(XAttribute xattr, XObjectChangeEventArgs e)
        {
        }
        #endregion G E N E S I S


        /// <summary>
        /// Adds an enum declaration hierarchy to the canonical model.
        /// </summary>
        public static XElement AddDeck<TDeck>() where TDeck : struct
        {
            // Build the declaration hierarchy and normalize its enum identity attributes to OPIDs.
            XElement
                deck =
                    typeof(TDeck).BuildNestedEnum()
                        .RenameIdAttributes();
            Model.Add(deck);
            return deck;
        }

        private static readonly object _eventHandlerGate = new();
        private static readonly Dictionary<Type, EventHandler> _dedicatedEventHandlers = new();

        /// <summary>
        /// Registers one process-lifetime handler for an exact event-argument type.
        /// </summary>
        /// <remarks>
        /// - The first registration for a type owns its dedicated handler; later registrations leave it unchanged.
        /// - The handler runs before FrameworkEventRaised, outside the registry lock.
        /// - Feature owners register here without adding dedicated events to the Framework public contract.
        /// </remarks>
        public static void RegisterEventHandler((Type ArgumentType, EventHandler Handler) registration)
        {
            var (argumentType, handler) = registration;
            if (argumentType is null || !typeof(EventArgs).IsAssignableFrom(argumentType) || handler is null)
            {
                throw new ArgumentException("A registration requires an EventArgs type and a handler.", nameof(registration));
            }

            lock (_eventHandlerGate)
            {
                if (!_dedicatedEventHandlers.ContainsKey(argumentType))
                {
                    _dedicatedEventHandlers.Add(argumentType, handler);
                }
            }
        }

        /// <summary>
        /// Receives application-wide broadcasts raised through the framework.
        /// </summary>
        public static event EventHandler? FrameworkEventRaised;

        /// <summary>
        /// Broadcasts arguments synchronously and returns the same instance after subscribers run.
        /// </summary>
        /// <remarks>
        /// The dedicated handler can update the arguments before general subscribers receive them.
        /// </remarks>
        public static T RaiseEvent<T>(FrameworkEventSender? sender, T args, [CallerMemberName] string? caller = null) where T : EventArgs
        {
            EventHandler? handler;
            lock (_eventHandlerGate)
            {
                _dedicatedEventHandlers.TryGetValue(args.GetType(), out handler);
            }

            handler?.Invoke(sender, args);
            FrameworkEventRaised?.Invoke(sender, args);
            return args;
        }

        /// <summary>
        /// Retains readiness state and announces changes through the framework event stream.
        /// </summary>
        public static FrameworkState FrameworkState
        {
            get => _frameworkState;
            set
            {
                if (!Equals(_frameworkState, value))
                {
                    _frameworkState = value;
                    RaiseEvent(
                        new FrameworkEventSender(
                            nameof(Framework), 
                            FrameworkEvent.PropertyChanged), 
                        new PropertyChangedEventArgs(nameof(FrameworkState)));
                }
            }
        }
        private static FrameworkState _frameworkState = default;
    }
}
