namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.ResolverFixtures
{
    public enum Nemesis_ResolverIdentity { Splash }

    [OnePageDiscoveryHint(" MissingName, Nemesis_SharedSplash ",
        "IVSoftware.OnePage.Portable.Prisma.Nemesis.ResolverFixtures.Right.Nemesis_SharedSplash")]
    public enum Nemesis_OrderedHintIdentity { Splash }

    [OnePageDiscoveryHint(" MissingName, Nemesis_ClassAlternative ")]
    public enum Nemesis_OverrideHintIdentity { Splash }

    [OnePageDiscoveryHint(" MissingName, AnotherMissingName ")]
    public enum Nemesis_MissingHintIdentity { Splash }

    [OnePageDiscoveryHint(nameof(Nemesis_ExcludedSplash))]
    public enum Nemesis_ExcludedHintIdentity { Splash }

    /// <summary>
    /// Names a portable splash contract without dictating a concrete class name.
    /// </summary>
    public interface IOnePageStartupSplash { }

    /// <summary>
    /// Isolates the static resolver proof from other loaded test implementations.
    /// </summary>
    public interface INemesis_StaticEntryContract { }

    /// <summary>
    /// Supplies a uniquely discoverable implementation with an unrelated concrete name.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_ArbitraryStaticRepresentation : INemesis_StaticEntryContract { }

    /// <summary>
    /// Supplies a concrete splash whose name differs from its portable contract.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public class StartupSplash : IOnePageStartupSplash { }

    /// <summary>
    /// Supplies an unusually named descendant in the same implementation chain.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_UnnamedSplash : StartupSplash { }

    /// <summary>
    /// Supplies an unrelated compatible branch for explicit preview arbitration.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_RivalSplash : IOnePageStartupSplash { }

    /// <summary>
    /// Supplies an abstract contract implementation that cannot be activated.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public abstract class Nemesis_AbstractSplash : IOnePageStartupSplash { }

    /// <summary>
    /// Supplies an open generic implementation that cannot be activated.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_OpenSplash<T> : IOnePageStartupSplash { }

    /// <summary>
    /// Remains visible to preview while declining automatic implementation selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    [OnePageDerivedType(false)]
    public sealed class Nemesis_ExcludedSplash : IOnePageStartupSplash { }

    /// <summary>
    /// Supplies a class-level fallback hint beneath the declaration enum's hints.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    [OnePageDiscoveryHint(" MissingClassName, Nemesis_ClassFallback ")]
    public abstract class Nemesis_HintedAnchor { }

    /// <summary>
    /// Supplies the class-level hint's uniquely named implementation.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_ClassFallback : Nemesis_HintedAnchor { }

    /// <summary>
    /// Supplies the declaration enum's preferred implementation of the hinted anchor.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_ClassAlternative : Nemesis_HintedAnchor { }
}

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.ResolverFixtures.Left
{
    /// <summary>
    /// Shares a simple name with another compatible branch to make a hint ambiguous.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_SharedSplash : IOnePageStartupSplash { }
}

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.ResolverFixtures.Right
{
    /// <summary>
    /// Supplies a full-name hint target despite a shared simple name.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_SharedSplash : IOnePageStartupSplash { }
}
