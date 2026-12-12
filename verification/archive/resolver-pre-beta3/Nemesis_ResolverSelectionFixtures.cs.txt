using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.PCI;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests.SelectionFixtures;

/// <summary>
/// Supplies exported synthetic lateral families for the preserved OPHW selection rules.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
public static class Nemesis_ResolverSelectionFixtures
{
    public enum ConventionalOrigin
    {
        Interface,
        Portable,
        Platform,
    }

    [OnePageDiscoveryHint("Nemesis_MissingSelectionHint, Nemesis_PriorityPlatform", "Nemesis_PriorityPortable, Nemesis_LaterPlatform, Nemesis_LaterPortable")]
    public enum ForwardHintOrder { View }

    [OnePageDiscoveryHint("Nemesis_MissingSelectionHint", "Nemesis_LaterPortable, Nemesis_LaterPlatform", "Nemesis_PriorityPlatform", "Nemesis_PriorityPortable")]
    public enum ReverseHintOrder { View }

    [OnePageDiscoveryHint("Nemesis_MissingSelectionHint", "Nemesis_PriorityPlatform")]
    public enum PlatformOnlyHint { View }

    public enum DeclaredAnchor
    {
        [OnePageTypes(typeof(Nemesis_ExplicitWeightedImpl))]
        ConcreteDeclaration,

        [OnePageTypes(typeof(INemesis_Weighted))]
        InterfaceDeclaration,
    }

    public enum OrderedCandidateDeclarations
    {
        [OnePageTypes(
            typeof(Nemesis_Conventional), typeof(Nemesis_AbstractCandidate),
            typeof(Nemesis_PriorityPlatform), typeof(Nemesis_PriorityPortable),
            typeof(Nemesis_LaterPlatform), typeof(Nemesis_LaterPortable))]
        Forward,

        [OnePageTypes(
            typeof(Nemesis_ConventionalImpl), typeof(Nemesis_AbstractCandidate),
            typeof(Nemesis_LaterPortable), typeof(Nemesis_LaterPlatform),
            typeof(Nemesis_PriorityPortable), typeof(Nemesis_PriorityPlatform))]
        Reverse,

        [OnePageTypes(typeof(Nemesis_PriorityPortable), typeof(Nemesis_OrderedUnary), typeof(Nemesis_LaterPlatform))]
        ConflictingUnary,
    }

    public enum NamedCandidateDeclarations
    {
        [OnePageTypes("Nemesis.OptionalPlatformSdk.UnavailableControl",
            nameof(Nemesis_PriorityPlatform), nameof(Nemesis_LaterPlatform), nameof(Nemesis_PriorityPortable))]
        AvailableFallback,
    }

    [OnePageDiscoveryHint("Nemesis_PriorityPlatform", "Nemesis_PriorityPortable")]
    public enum ExhaustedCandidateDeclarations
    {
        [OnePageTypes(typeof(Nemesis_Conventional), typeof(Nemesis_PriorityPortable))]
        MissingPlatform,

        [OnePageTypes(typeof(string), typeof(Nemesis_AbstractCandidate))]
        MissingBoth,
    }

    public enum StandardFallback { View }

    public interface INemesis_Conventional : IOnePageMappable { }
    public interface INemesis_Hinted : IOnePageMappable { }
    public interface INemesis_Weighted : IOnePageMappable { }
    public interface IOnePageResolverSelectionFallback : IOnePageMappable { }

    /// <summary>
    /// Supplies an applicable component contract with no concrete type to propose.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public abstract class Nemesis_AbstractCandidate : Nemesis_SelectionMappable, INemesis_Hinted, IOnePagePlatformContext, IOnePagePortableContext { }

    /// <summary>
    /// Supplies an ordered candidate that can fill both roles as a single object.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_OrderedUnary : Nemesis_SelectionMappable, INemesis_Hinted, IOnePageUnary { }

    /// <summary>
    /// Provides mappable state without belonging to either discoverable lateral role.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// - Resolver tests inspect Types only; constructors count any accidental realization.
    /// </remarks>
    public abstract class Nemesis_SelectionMappable : IOnePageMappable
    {
        protected Nemesis_SelectionMappable()
        {
            ConstructionCount++;
            PXOP = XOP;
        }

        public static int ConstructionCount { get; private set; }
        public Enum OnePageId { get; set; } = ConventionalOrigin.Interface;
        public XElement XOP { get; } = new("fixture");
        public XElement PXOP { get; set; }
        public IOnePageDualKeyLookup? DKL => null;
        public PCIAuthorityDictionary PCIAuthorities { get; } = new();
        public IOnePagePortableContext? PortableContext
        {
            get => this as IOnePagePortableContext;
            set => throw new NotSupportedException("Type-only resolver candidates must not attach laterals.");
        }
        IOnePagePortableContext IOnePageMappable.PortableContext => PortableContext!;
        public IOnePagePlatformContext? PlatformContext
        {
            get => this as IOnePagePlatformContext;
            set => throw new NotSupportedException("Type-only resolver candidates must not attach laterals.");
        }

        public void OnPortablePropertyChanged(object? sender, PortablePropertyChangedEventArgs e)
            => throw new NotSupportedException("Type-only resolver candidates must not deliver notifications.");

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Supplies an exported platform candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_Conventional : Nemesis_SelectionMappable, INemesis_Conventional, IOnePagePlatformContext { }

    /// <summary>
    /// Supplies an exported portable candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_ConventionalImpl : Nemesis_SelectionMappable, INemesis_Conventional, IOnePagePortableContext { }

    /// <summary>
    /// Supplies an exported platform candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_Hinted : Nemesis_SelectionMappable, INemesis_Hinted, IOnePagePlatformContext { }

    /// <summary>
    /// Supplies an exported portable candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_HintedImpl : Nemesis_SelectionMappable, INemesis_Hinted, IOnePagePortableContext { }

    /// <summary>
    /// Supplies an exported platform candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_PriorityPlatform : Nemesis_SelectionMappable, INemesis_Hinted, IOnePagePlatformContext { }

    /// <summary>
    /// Supplies an exported portable candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_PriorityPortable : Nemesis_SelectionMappable, INemesis_Hinted, IOnePagePortableContext { }

    /// <summary>
    /// Supplies an exported platform candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_LaterPlatform : Nemesis_SelectionMappable, INemesis_Hinted, IOnePagePlatformContext { }

    /// <summary>
    /// Supplies an exported portable candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_LaterPortable : Nemesis_SelectionMappable, INemesis_Hinted, IOnePagePortableContext { }

    /// <summary>
    /// Supplies an exported platform candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_Weighted : Nemesis_SelectionMappable, INemesis_Weighted, IOnePagePlatformContext { }

    /// <summary>
    /// Supplies an exported portable candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_WeightedImpl : Nemesis_SelectionMappable, INemesis_Weighted, IOnePagePortableContext { }

    /// <summary>
    /// Supplies an exported platform candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_ExplicitWeighted : Nemesis_SelectionMappable, INemesis_Weighted, IOnePagePlatformContext { }

    /// <summary>
    /// Supplies an exported portable candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_ExplicitWeightedImpl : Nemesis_SelectionMappable, INemesis_Weighted, IOnePagePortableContext { }

    /// <summary>
    /// Supplies an exported platform candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class OnePageStdResolverSelectionFallback : Nemesis_SelectionMappable, IOnePageResolverSelectionFallback, IOnePagePlatformContext { }

    /// <summary>
    /// Supplies an exported portable candidate for preserved resolver selection.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class OnePageStdResolverSelectionFallbackImpl : Nemesis_SelectionMappable, IOnePageResolverSelectionFallback, IOnePagePortableContext { }
}
