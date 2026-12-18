using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Mappable.Staged;
using IVSoftware.Portable.Xml.Linq;
using System;

namespace IVSoftware.OnePage.Portable.Mappable;

internal sealed partial class OnePageFramework : IOnePageFramework
{
    /// <summary>
    /// Connects the canonical model and process-lifetime binding hooks once for this owner.
    /// </summary>
    internal OnePageFramework()
    {
        _model.Changing += OnXObjectChanging;
        _model.Changed += OnXObjectChanged;
        RegisterEventHandler((typeof(PreviewTypeEventArgs), OnPreviewType));
        XBoundAttribute.ObjectBound += OnObjectBound;
        XBoundAttribute.BoundObjectChanged += OnBoundObjectChanged;
    }

    /// <summary>
    /// Gives typed preview subscribers the registered arbitration arguments.
    /// </summary>
    internal void OnPreviewType(object? sender, EventArgs args)
        => PreviewType?.Invoke(sender, (PreviewTypeEventArgs)args);

    /// <summary>
    /// Gives the application the final word on proposed OnePage lateral types.
    /// </summary>
    public event EventHandler<PreviewTypeEventArgs>? PreviewType;
}
