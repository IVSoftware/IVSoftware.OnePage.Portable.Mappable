using IVSoftware.OnePage.Portable.Mappable.Events;
using System;

namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class Framework
{
    /// <summary>
    /// Gives typed preview subscribers the registered arbitration arguments.
    /// </summary>
    internal static void OnPreviewType(object? sender, EventArgs args)
        => PreviewType?.Invoke(sender, (PreviewTypeEventArgs)args);

    /// <summary>
    /// Gives the application the final word on proposed OnePage lateral types.
    /// </summary>
    public static event EventHandler<PreviewTypeEventArgs>? PreviewType;
}
