using System.ComponentModel;

namespace IVSoftware.OnePage.Portable.Events;

/// <summary>
/// Gives the application final say over a portable contract's concrete representation.
/// </summary>
public sealed class PreviewTypeEventArgs : HandledEventArgs
{
    internal PreviewTypeEventArgs(Enum onePageId, Type contractType, Type[] candidates, Type? bestUI)
    {
        OnePageId = onePageId;
        ContractType = contractType;
        Candidates = Array.AsReadOnly(candidates);
        BestUI = bestUI;
    }

    /// <summary>
    /// Identifies the declaration or component requesting resolution.
    /// </summary>
    public Enum OnePageId { get; }

    /// <summary>
    /// Retains the contract that every selected implementation must satisfy.
    /// </summary>
    public Type ContractType { get; }

    /// <summary>
    /// Exposes the compatible concrete implementations without granting inventory mutation.
    /// </summary>
    public IReadOnlyList<Type> Candidates { get; }

    /// <summary>
    /// Allows a compatible selection or a null veto before construction.
    /// </summary>
    public Type? BestUI { get; set; }

    /// <summary>
    /// Raises OPHW's application-wide preview through the canonical Framework event owner.
    /// </summary>
    public static PreviewTypeEventArgs Raise(PreviewTypeEventArgs e) => Framework.RaiseEvent(e);
}
