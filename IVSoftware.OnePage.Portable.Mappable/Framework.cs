using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Mappable.Util;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable;

/// <summary>
/// Maintains the Model for a OnePage application.
/// </summary>
[Agent(AgentGuidance.ExplicitlyNotApproved)]
public static partial class Framework
{
    /// <summary>
    /// 
    /// </summary>
    private static void OnObjectBound(object? sender, ObjectBoundEventArgs e)
    {
        // Ensure specific OP concrete Collections.OPDualKeyLookupImpl() type.
        if (e.BoundObject is XBoundAttribute xba)
        {
            if (Enum.TryParse(xba.Name.LocalName, out StdOnePageXAttributeName attr))
            {
                switch (attr)
                {
                    case StdOnePageXAttributeName.opid:
                        if (xba.Parent is { } xop)
                        {
                            if (xba.Tag is Enum opid)
                            {
                                // Gabriel: Here's where we arbitrate the OPIDs
                                return;
                            }
                        }
                        else
                        {   /* G T K */
                            /* Deferred until XOP joins the Model. */
                        }
                        break;
                    case StdOnePageXAttributeName.opdkl:
                        { }
                        break;
                    default:
                        break;
                }
            }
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
            else
            {
                if(xba.Tag is IOnePageMappable)
                {

                }
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    private static void OnBoundObjectChanged(object? sender, ObjectBoundEventArgs e)
    {
        if( sender is XBoundAttribute xba)
        {
            if(Enum.TryParse(xba.Name.LocalName, out StdOnePageXAttributeName attr))
            {
                switch (attr)
                {
                    case StdOnePageXAttributeName.opid:
                        if(xba.Parent is { } xop)
                        {
                            if(xba.Tag is Enum opid)
                            {
#if DEBUG
                                throw new NotImplementedException("ToDo");
#endif
                                return;
                            }
                        }
                        else
                        {   /* G T K */
                            /* Deferred until XOP joins the Model. */
                        }
                        break;
                    default:
                        break;
                }

            }
            if(xba.Tag is IOnePageMappable opm)
            {
                if(xba.Parent is XElement xop)
                {
                    // [Agent("Preserve empty clause.)]
                }
                else
                {
                    // [Agent("Preserve empty clause.)]
                }
            }
            else
            {
                // [Agent("Preserve empty clause.)]
            }
        }
        else
        {
            // [Agent("Preserve empty clause.)]
        }
    }

    public static XElement Model
    {
        get
        {
            if (_model is null)
            {
                _model = new XElement("model");
                _model.Changing += OnXObjectChanging;
                _model.Changed += OnXObjectChanged;
            }
            return _model;
        }
    }
    static XElement? _model = null;

    #region G E N E S I S

    internal static DisposableHost DHostSuspendObjectChanges { get; } = new();
    public static bool IsSuspendObjectChanges
    {
        get
        {
            lock (_lock)
            {
                return !DHostSuspendObjectChanges.IsZero();
            }
        }
    }
    static object _lock = new();

    /// <summary>
    /// Holds former parents by XML object until the change is handled or the watchdog expires.
    /// </summary>
    readonly static XObjectRemovedEventDictionary _dictRemovedEvents = new();

    /// <summary>
    /// Captures an XML object's parent before removal detaches it from the model.
    /// </summary>
    private static void OnXObjectChanging(object? sender, XObjectChangeEventArgs e)
    {
        if (DHostSuspendObjectChanges.IsZero())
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
    /// OnePage GENESIS Hooks triggered e.g. when portable implementations come
    /// online in the XML framework model. Philosophically: The XObject.Changed signalling is the
    /// deck's heartbeat; anything that is dynamically added, removed, or modified can be intercepted
    /// in one of the two Changed methods. 
    /// - One aspect is the automatic promotion to full UI visibility, typically informed by
    ///   runtime types declared via attributes on OnePageId members.
    /// - It can also be an ideal detection point for setting visual themes (which are non-declarative
    ///   in nature) in response to components that are essentially sending push notifications.
    /// </summary>
    /// <remarks>
    /// As a gentle reminder, Framework.Model is a static, standard issue XElement and
    /// the Changed and Changing events are all part of the System.Xml.Linq namespace. In
    /// other words, the handlers themselves are ordinary citizens where OnePage gains leverage.
    /// </remarks>
    private static void OnXObjectChanged(object? sender, XObjectChangeEventArgs e)
    {
        if (DHostSuspendObjectChanges.IsZero())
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
    private static void OnXElementChanged(XElement xel, XObjectChangeEventArgs e)
    {
        XObjectChangeEventArgs eventArgs = e;
        switch (e.ObjectChange)
        {
            case XObjectChange.Add:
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
    private static void OnXBoundAttributeChanged(XBoundAttribute xba, XObjectChangeEventArgs e)
    {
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

    public static FrameworkState FrameworkState
    {
        get => _frameworkState;
        set
        {
            if (!Equals(_frameworkState, value))
            {
                _frameworkState = value;
                RaiseEvent(
                    new(
                        nameof(Framework), 
                        FrameworkEvent.PropertyChanged), 
                    new PropertyChangedEventArgs(nameof(FrameworkState)));
            }
        }
    }
    static FrameworkState _frameworkState = default;
}
