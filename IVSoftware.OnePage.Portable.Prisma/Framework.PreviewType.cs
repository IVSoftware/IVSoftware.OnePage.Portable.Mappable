using IVSoftware.OnePage.Portable.Events;

namespace IVSoftware.OnePage.Portable;

public static partial class Framework
{
    static Framework()
    {
        RegisterEventHandlers(
            (typeof(PreviewTypeEventArgs), OnPreviewType),
            (typeof(ModifiersRequestEventArgs),
                (sender, args) => ModifiersRequest?.Invoke(sender, (ModifiersRequestEventArgs)args)));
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
