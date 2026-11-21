namespace IVSoftware.OnePage.Portable.Events;

/// <summary>
/// Carries the platform's input modifiers for a synchronous request.
/// </summary>
public class ModifiersRequestEventArgs : EventArgs
{
    /// <summary>
    /// Gets or sets the modifier flags, which default to zero if the request goes unanswered.
    /// </summary>
    public OnePageModifier Modifiers { get; set; }
}
