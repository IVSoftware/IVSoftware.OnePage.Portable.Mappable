using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable;

/// <summary>
/// Owns the process-lifetime portable root and low-level lateral activation events.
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
                _model.Changed += OnXObjectChanged;
            }
            return _model;
        }
    }
    static XElement? _model = null;




    #region G E N E S I S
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
                break;
            case XAttribute xattr:
                OnXAttributeChanged(xattr, e);
                break;
        }
    }

    private static void OnXElementChanged(XElement xel, XObjectChangeEventArgs e)
    {
        DualKeyLookup? dklScope = null;
        switch (e.ObjectChange)
        {
            case XObjectChange.Add:
                foreach (var desc in Model.Descendants())
                {
                    foreach (var xba in desc.Attributes().OfType<XBoundAttribute>())
                    {
                        if (xba.Tag is IOnePageMappable opm)
                        {
                            opm.OnFrameworkAddedXOP(dklScope: dklScope);
                        }
                    }
                }
                break;
            case XObjectChange.Remove:
                throw new NotImplementedException("ToDo");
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
