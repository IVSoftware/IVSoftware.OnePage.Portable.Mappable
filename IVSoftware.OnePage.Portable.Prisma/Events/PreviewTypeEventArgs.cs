using System.ComponentModel;

namespace IVSoftware.OnePage.Portable.Events;

/// <summary>
/// Gives the application final say over a portable contract's concrete representation.
/// </summary>
public sealed class PreviewTypeEventArgs : HandledEventArgs
{
    internal PreviewTypeEventArgs(Enum onePageId, Type contractType, Type[] candidates, Type? bestUI,
        Type? mostDerivedPlatformType, Type? mostDerivedPortableType)
    {
        OnePageId = onePageId;
        ContractType = contractType;
        Candidates = Array.AsReadOnly(candidates);
        MostDerivedPlatformType = mostDerivedPlatformType;
        MostDerivedPortableType = mostDerivedPortableType;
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
    /// Exposes the unique most-derived eligible platform type before preview.
    /// </summary>
    /// <remarks>
    /// Null means the role is unavailable or ambiguous in this resolution.
    /// </remarks>
    public Type? MostDerivedPlatformType { get; }

    /// <summary>
    /// Exposes the unique most-derived eligible portable type before preview.
    /// </summary>
    /// <remarks>
    /// Null means the role is unavailable or ambiguous in this resolution.
    /// </remarks>
    public Type? MostDerivedPortableType { get; }

    /// <summary>
    /// Allows the final compatible selection from either role, or a null veto before construction.
    /// </summary>
    public Type? BestUI { get; set; }

    /// <summary>
    /// Raises OPHW's application-wide preview through the canonical Framework event owner.
    /// </summary>
    public static PreviewTypeEventArgs Raise(PreviewTypeEventArgs e) => Framework.RaiseEvent(e);
}
