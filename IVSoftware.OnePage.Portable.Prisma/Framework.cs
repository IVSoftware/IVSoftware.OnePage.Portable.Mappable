using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Util;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable;

/// <summary>
/// Maintains the Model for a OnePage application.
/// </summary>
public static partial class Framework
{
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
    /// <summary>
    /// Holds former parents by XML object until the change is handled or the watchdog expires.
    /// </summary>
    static XObjectRemovedEventDictionary _dictRemovedEvents = new();

    /// <summary>
    /// Captures an XML object's parent before removal detaches it from the model.
    /// </summary>
    private static void OnXObjectChanging(object? sender, XObjectChangeEventArgs e)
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
            RaiseEvent(xop, eventArgs);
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
    private static volatile (Type ArgumentType, EventHandler Handler)[] _dedicatedEventHandlers = [];

    /// <summary>
    /// Registers an ordered group of dedicated framework event handlers.
    /// </summary>
    /// <remarks>
    /// - Registrations last for the application process. The first handler registered
    ///   for the exact runtime argument type runs before FrameworkEventRaised.
    /// - This is to avoid declaring permanent dedicated events in the Framework public contract.
    /// </remarks>
    public static void RegisterEventHandlers(params (Type ArgumentType, EventHandler Handler)[] handlers)
    {
        if (handlers is null)
        {
            throw new ArgumentNullException(nameof(handlers));
        }

        foreach (var (argumentType, handler) in handlers)
        {
            if (argumentType is null || !typeof(EventArgs).IsAssignableFrom(argumentType) || handler is null)
            {
                throw new ArgumentException("Each registration requires an EventArgs type and a handler.", nameof(handlers));
            }
        }

        lock (_eventHandlerGate)
        {
            var registrations = _dedicatedEventHandlers;
            var previousCount = registrations.Length;
            Array.Resize(ref registrations, previousCount + handlers.Length);
            handlers.CopyTo(registrations, previousCount);
            _dedicatedEventHandlers = registrations;
        }
    }

    /// <summary>
    /// Receives application-wide broadcasts raised through the framework.
    /// </summary>
    public static event EventHandler? FrameworkEventRaised;

    /// <summary>
    /// Lets the platform supply the current input modifiers during dispatch.
    /// </summary>
    public static event EventHandler<ModifiersRequestEventArgs>? ModifiersRequest;

    /// <summary>
    /// Fluently broadcast arguments with the framework name as sender and returns them after dispatch.
    /// </summary>
    public static T RaiseEvent<T>(T args) where T : EventArgs
        => RaiseEvent(nameof(Framework), args);

    /// <summary>
    /// Broadcasts arguments synchronously and returns the same instance after subscribers run.
    /// </summary>
    /// <remarks>
    /// The dedicated handler can update the arguments before general subscribers receive them.
    /// </remarks>
    public static T RaiseEvent<T>(object sender, T args) where T : EventArgs
    {
        var argumentType = args.GetType();
        foreach (var (registeredType, handler) in _dedicatedEventHandlers)
        {
            if (registeredType == argumentType)
            {
                handler(sender, args);
                break;
            }
        }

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
                RaiseEvent(new PropertyChangedEventArgs(nameof(FrameworkState)));
            }
        }
    }
    static FrameworkState _frameworkState = default;
}
