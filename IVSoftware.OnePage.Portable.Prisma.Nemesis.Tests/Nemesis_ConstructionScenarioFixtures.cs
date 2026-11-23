using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.StdImpl;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests;

/// <summary>
/// Nemesis-generated platform lateral retaining the real portable context in either construction direction.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - The public portable-context constructor supports the real framework construction seam.
/// - The platform-first constructor directly creates the known portable type.
/// - The portable-first constructor attaches the supplied counterpart and preserves its XOP.
/// </remarks>
public sealed class NemesisPlatformLateral : IOnePagePlatformContext
{
    private readonly IOnePagePortableContext _portable;
    public static int ConstructionCount { get; private set; }

    public NemesisPlatformLateral()
    {
        ConstructionCount++;
        _portable = new NemesisPlatformLateralImpl(this);
    }

    public NemesisPlatformLateral(IOnePagePortableContext portable)
    {
        ConstructionCount++;
        _portable = portable;
        ((IOnePageLateral)portable).PlatformContext = this;
    }

    public Enum OnePageId => _portable.OnePageId;
    public XElement XOP => _portable.XOP;
    public XElement PXOP => _portable.PXOP;
    public DualKeyLookup? DKL => _portable.DKL;
    public IOnePagePortableContext PortableContext => _portable;
    public IOnePagePlatformContext PlatformContext => this;
    IOnePagePortableContext? IOnePageLateral.PortableContext
    {
        get => _portable;
        set { if (!ReferenceEquals(value, _portable)) throw new InvalidOperationException("The fixture retains its original portable peer."); }
    }
    IOnePagePlatformContext? IOnePageLateral.PlatformContext
    {
        get => this;
        set { if (!ReferenceEquals(value, this)) throw new InvalidOperationException("The platform fixture represents itself."); }
    }
    void IOnePagePlatformContext.OnPortablePropertyChanged(object? sender, PortablePropertyChangedEventArgs e)
        => PropertyChanged?.Invoke(sender, e);

    public event PropertyChangedEventHandler? PropertyChanged;
    public void Emit(string propertyName) => PropertyChanged?.Invoke(this, new PlatformPropertyChangedEventArgs(this, propertyName));
}

/// <summary>
/// Nemesis-generated portable counterpart conventionally paired with NemesisPlatformLateral.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
public sealed class NemesisPlatformLateralImpl : OnePageMappableImpl
{
    public static int ConstructionCount { get; private set; }

    public NemesisPlatformLateralImpl()
    {
        ConstructionCount++;
        Nemesis_ConstructionScenario.AttachDiscoveredPlatform(this);
    }

    public NemesisPlatformLateralImpl(IOnePagePlatformContext platform) : base(platform)
    {
        ConstructionCount++;
        ((IOnePageLateral)this).PortableContext = this;
    }

    public void Emit(string propertyName) => OnPropertyChanged(propertyName);
}

/// <summary>
/// Nemesis-generated portable anchor with no conventionally named platform counterpart.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - A preview handler must supply NemesisPlatformLateral for this scenario.
/// </remarks>
public sealed class NemesisPreviewSuppliedImpl : OnePageMappableImpl
{
    public static int ConstructionCount { get; private set; }

    public NemesisPreviewSuppliedImpl()
    {
        ConstructionCount++;
        Nemesis_ConstructionScenario.AttachDiscoveredPlatform(this);
    }
}

/// <summary>
/// Exercises optional platform discovery through the maintained type resolver.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; portable-only counterpart for the existing construction scenario.
/// </remarks>
public sealed class Nemesis_PortableOnlyImpl : OnePageMappableImpl
{
    public Nemesis_PortableOnlyImpl() => Nemesis_ConstructionScenario.AttachDiscoveredPlatform(this);
}

/// <summary>
/// Realizes the optional platform type selected for an existing portable fixture.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
internal static class Nemesis_ConstructionScenario
{
    internal static void AttachDiscoveredPlatform(OnePageMappableImpl portable)
    {
        ((IOnePageLateral)portable).PortableContext = portable;
        var platformType = Framework.OnePageTypeResolver.Resolve(portable.OnePageId, portable.GetType()).BestUI;
        if (platformType is null)
            return;

        var constructor = platformType.GetConstructor([typeof(IOnePagePortableContext)])
            ?? throw new MissingMethodException(platformType.FullName, ".ctor(IOnePagePortableContext)");
        constructor.Invoke([portable]);
    }
}
