namespace IVSoftware.OnePage.Portable.Enums;

/// <summary>
/// Identifies native activation and locally recognized hold input.
/// </summary>
public enum OnePageClickableEventType { Pressed, Clicked, Released, LongPressed }

/// <summary>
/// Records the outcome of an owned clickable delivery lifetime.
/// </summary>
public enum OnePageClickableCompletion { Pending, Completed, Superseded, Faulted }
