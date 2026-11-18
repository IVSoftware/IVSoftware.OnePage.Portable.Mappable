using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.Events;

namespace IVSoftware.OnePage.Portable;

/// <summary>
/// Adapts caller-supplied inventories and local previews to Framework.OnePageTypeResolver.
/// </summary>
/// <remarks>
/// All selection rules and application-wide preview dispatch belong to the static framework resolver.
/// Retaining this adapter preserves existing portable verification and caller-specific discovery inputs.
/// </remarks>
public sealed class OnePageTypeResolver
{
    public OnePageTypeResolver(Func<IEnumerable<Type>>? discoverTypes = null) => this.discoverTypes = discoverTypes;
    private readonly Func<IEnumerable<Type>>? discoverTypes;

    /// <summary>
    /// Offers a caller-local preview before the application's static Framework.PreviewType event.
    /// </summary>
    public event EventHandler<PreviewTypeEventArgs>? PreviewType;

    public Type? Resolve(Enum onePageId, Type contractType) =>
        Resolve(onePageId, contractType, OnePageLateralPreference.PreferUI);

    public Type? Resolve(Enum onePageId, Type contractType, OnePageLateralPreference preference) =>
        Framework.OnePageTypeResolver.ResolveCore(onePageId, contractType, preference, this, discoverTypes, PreviewType);
}
