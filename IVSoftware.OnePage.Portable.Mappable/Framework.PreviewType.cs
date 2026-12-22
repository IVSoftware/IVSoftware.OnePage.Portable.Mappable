using IVSoftware.Portable.Xml.Linq;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable.Events;

namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class Framework
{
    static Framework()
    {
        RegisterEventHandler((typeof(PreviewTypeEventArgs), OnPreviewType));
        XBoundAttribute.ObjectBound += OnObjectBound;
        XBoundAttribute.BoundObjectChanged += OnBoundObjectChanged;
    }

    /// <summary>
    /// Forwards registered preview argument types through the same static arbitration hook.
    /// </summary>
    internal static void OnPreviewType(object? sender, EventArgs args)
        => PreviewType?.Invoke(sender, (PreviewTypeEventArgs)args);

    /// <summary>
    /// Gives the application the final word on the proposed OnePage lateral types.
    /// </summary>
    public static event EventHandler<PreviewTypeEventArgs>? PreviewType;
}
