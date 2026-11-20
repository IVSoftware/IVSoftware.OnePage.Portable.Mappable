using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Util;
using IVSoftware.Portable.Xml.Linq;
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
    static XObjectRemovedEventDictionary _dictRemovedEvents = new();

    private static void OnXObjectChanging(object? sender, XObjectChangeEventArgs e)
    {
        switch (e.ObjectChange)
        {
            case XObjectChange.Remove:
                switch (sender)
                {
                    case XElement xel:
                        _dictRemovedEvents[xel] = new XObjectRemovedEventArgs(xel.Parent);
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
                _dictRemovedEvents.Remove(xel);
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

    private static void OnXElementChanged(XElement xel, XObjectChangeEventArgs e)
    {
        switch (e.ObjectChange)
        {
            case XObjectChange.Add:
                foreach (var desc in Model.Descendants())
                {
                    foreach (var xba in desc.Attributes().OfType<XBoundAttribute>())
                    {
                        if (xba.Tag is IOnePageMappable opm)
                        {
                            throw new NotImplementedException("ToDo");
                            // opm.OnFrameworkAddedXOP(dklScope: dklScope);
                        }
                    }
                }
                break;
            case XObjectChange.Remove:
                foreach (var desc in Model.Descendants())
                {
                    foreach (var xba in desc.Attributes().OfType<XBoundAttribute>())
                    {
                        if (xba.Tag is IOnePageMappable opm)
                        {
                            throw new NotImplementedException("ToDo");
                            // opm.OnFrameworkRemovedXOP(dklScope: dklScope);
                        }
                    }
                }
                break;
        }
    }

    private static void OnXBoundAttributeChanged(XBoundAttribute xba, XObjectChangeEventArgs e)
    {
    }

    private static void OnXAttributeChanged(XAttribute xattr, XObjectChangeEventArgs e)
    {
    }
    #endregion G E N E S I S

    /// <summary>
    /// Receives application-wide broadcasts raised through the framework.
    /// </summary>
    public static event EventHandler? FrameworkEventRaised;

    /// <summary>
    /// Broadcasts arguments with the framework name as sender and returns them after dispatch.
    /// </summary>
    public static T RaiseEvent<T>(T args) where T : EventArgs
        => RaiseEvent(nameof(Framework), args);

    /// <summary>
    /// Broadcasts arguments synchronously and returns the same instance after subscribers run.
    /// </summary>
    public static T RaiseEvent<T>(object sender, T args) where T : EventArgs
    {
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
                // OnPropertyChanged();
            }
        }
    }
    static FrameworkState _frameworkState = default;
}
