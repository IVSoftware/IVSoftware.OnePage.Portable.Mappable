using IVSoftware.OnePage.Portable.Mappable.Events;
using System;

namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class Framework
{
    /// <summary>
    /// Forwards preview arbitration through the shared framework owner.
    /// </summary>
    internal static void OnPreviewType(object? sender, EventArgs args)
        => _instance.OnPreviewType(sender, args);

    /// <summary>
    /// Preserves the typed preview hook on the instance's event stream.
    /// </summary>
    public static event EventHandler<PreviewTypeEventArgs>? PreviewType
    {
        add => _instance.PreviewType += value;
        remove => _instance.PreviewType -= value;
    }
}
