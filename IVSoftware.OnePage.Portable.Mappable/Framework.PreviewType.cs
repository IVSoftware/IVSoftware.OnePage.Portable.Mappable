using IVSoftware.OnePage.Portable.Mappable.Events;
using System;

namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class Framework
{
    /// <summary>
    /// Interprets the standard preview identity as an ordinary broadcast subscriber.
    /// </summary>
    internal static void OnPreviewType(object? sender, EventArgs args)
    {
        if (sender is FrameworkEventSender { EventId: StdFrameworkEventId.PreviewType } &&
            args is PreviewTypeEventArgs preview)
            PreviewType?.Invoke(sender, preview);
    }

    /// <summary>
    /// Gives the application the final word on proposed OnePage lateral types.
    /// </summary>
    public static event EventHandler<PreviewTypeEventArgs>? PreviewType;
}
