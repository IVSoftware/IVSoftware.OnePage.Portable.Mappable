using IVSoftware.OnePage.Portable.Interface.Framework;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;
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
        [OnePageSkill("Deterministic bootstrap and tab ownership",
            "Framework installs the model and binding hooks, creates the tab manager, activates tab zero and binds the manager to Framework.Model as optm.",
            "Each tab retains its own XOP and DKL. Framework.Tabs.DKL[index] exposes that lookup before a deck or presentation is needed.",
            "Ad hoc provisioning is low impedance even without UseOnePage<T>. Construct an ordinary mappable in the intended tab and give it a deterministic OnePageId.",
            "A deck binds laterally to its tab. Optional presentation services bind laterally to the manager. A tab index and a deck OPID serve different purposes.")]
        static Framework()
        {
            Model.Changing += OnXObjectChanging;
            Model.Changed += OnXObjectChanged;
            FrameworkEventRaised += OnPreviewType;
            XBoundAttribute.ObjectBound += OnObjectBound;
            XBoundAttribute.BoundObjectChanged += OnBoundObjectChanged;

            Tabs = new OPTabManagerImpl();
            Tabs.ActivateTab(0);
            using (ModelChangeAuthorityHost.RequestAuthority(ModelChangeAuthority.Bootstrap))
            {
                Model.SetBoundAttributeValue(Tabs, nameof(StdOnePageXAttributeName.optm),
                    text: $"[{Tabs.OnePageId.ToFullKey()}]");
            }
        }
        public static IOnePageTabManager Tabs { get; }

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
                        if (xba.WithPreferredContext(out var resultContext).Tag is IDualKeyLookup unk && xba.Tag is not IOnePageDualKeyLookup)
                        {
                            var replacement = new Collections.OPDualKeyLookupImpl();
                            foreach (var key in unk.EnumKeys) replacement[key] = unk[key];
                            xba.Tag = replacement;
                        }

                        if (xba is IOnePageMappable && sender is XElement xel)
                        {
                            var dkl = xel.AncestorOfType<IOnePageDualKeyLookup>();
                            if (xel.CanUpgradeOPID(out var opid, dkl).ToBoolean(out CanUpgradeOPIDResult resultOPID))
                            {
                                xel.ExecuteUpgradeOPID(opid!, dkl);
                            }
                            else
                            {

                                switch (resultOPID)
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
                                            $"Unexpected OPID upgrade result: {resultOPID}.");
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
        public static XElement Model { get; } = new(nameof(StdOnePageXElementName.model));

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
                RaiseEvent(xop.AsFrameworkEventSender((Enum)StdFrameworkEventId.XElementChanged), eventArgs);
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
        /// Broadcasts envelopes without interpreting their enum identity or payload.
        /// </summary>
        public static event EventHandler? FrameworkEventRaised;

        /// <summary>
        /// Broadcasts arguments synchronously and returns the same instance after subscribers run.
        /// </summary>
        /// <remarks>
        /// Subscribers interpret their own event identities and may update the shared arguments.
        /// </remarks>
        public static T RaiseEvent<T>(FrameworkEventSender? sender, T args, [CallerMemberName] string? caller = null) where T : EventArgs
        {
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
                            StdFrameworkEventId.PropertyChanged),
                        new PropertyChangedEventArgs(nameof(FrameworkState)));
                }
            }
        }
        private static FrameworkState _frameworkState = default;
    }
}
