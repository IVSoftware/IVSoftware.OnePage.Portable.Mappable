using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.PCI;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Supplies public synthetic lateral types for preview and cache verification.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - Exported types exercise Common's actual inventory; no constructor should run during resolution.
/// </remarks>
public static class Nemesis_ResolverLifecycleFixtures
{
    public static int ConstructionCount { get; private set; }

    public enum Identity
    {
        Preview,
        Cache,
        CacheOther,
        Generic,
        Roles,
        Derived,
        MissingType,
    }

    public enum AutoIdentity { Create }

    public interface INemesisLifecycleView : IOnePageMappable { }

    /// <summary>
    /// Provides synthetic mappable state and counts accidental realization.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public abstract class Mappable : IOnePageMappable
    {
        protected Mappable() => ConstructionCount++;

        public Enum OnePageId { get; set; } = Identity.Preview;
        public XElement XOP { get; } = new("fixture");
        public XElement PXOP { get; set; } = new("fixture-parent");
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

        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    /// <summary>
    /// Supplies the conventional platform proposal.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class NemesisLifecycleView : Mappable, INemesisLifecycleView, IOnePagePlatformContext { }

    /// <summary>
    /// Supplies the conventional portable proposal.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class NemesisLifecycleViewImpl : Mappable, INemesisLifecycleView, IOnePagePortableContext { }

    /// <summary>
    /// Supplies an application-selected alternate platform proposal.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class NemesisLifecycleAlternative : Mappable, INemesisLifecycleView, IOnePagePlatformContext { }

    /// <summary>
    /// Supplies a synthetic component owning both lateral roles.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class NemesisLifecycleUnary : Mappable, INemesisLifecycleView, IOnePageUnary { }

    public interface INemesisDerivedBase : IOnePageMappable { }
    public interface INemesisDerivedView : INemesisDerivedBase { }

    [OnePageDerivedType(false)]
    public interface INemesisDerivedExcluded : INemesisDerivedView { }

    /// <summary>
    /// Exposes the opted-out interface chain from a platform proposal.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class NemesisDerivedView : Mappable, INemesisDerivedExcluded, IOnePagePlatformContext { }

    /// <summary>
    /// Exposes the opted-out interface chain from a portable proposal.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class NemesisDerivedViewImpl : Mappable, INemesisDerivedExcluded, IOnePagePortableContext { }
}
