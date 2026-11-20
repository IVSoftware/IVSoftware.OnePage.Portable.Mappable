using IVSoftware.OnePage.Portable.Events;

namespace IVSoftware.OnePage.Portable;

public static partial class Framework
{
    static Framework()
    {
        RegisterEventHandlers(
            (typeof(PreviewTypeEventArgs),
                (sender, args) => PreviewType?.Invoke(sender, (PreviewTypeEventArgs)args)));
    }

    /// <summary>
    /// Gives the application the final word on the proposed OnePage lateral types.
    /// </summary>
    public static event EventHandler<PreviewTypeEventArgs>? PreviewType;
}
