using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.StdImpl;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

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
        portable.PlatformContext = this;
    }

    public Enum OnePageId
    {
        get => _portable.OnePageId;
        set => _portable.OnePageId = value;
    }
    public XElement XOP => _portable.XOP;
    public XElement PXOP
    {
        get => _portable.PXOP;
        set => _portable.PXOP = value;
    }
    public DualKeyLookup? DKL => _portable.DKL;
    public IOnePagePortableContext PortableContext => _portable;
    public IOnePagePlatformContext PlatformContext => this;
    IOnePagePortableContext? IOnePagePlatformContext.PortableContext
    {
        get => _portable;
        set { if (!ReferenceEquals(value, _portable)) throw new InvalidOperationException("The fixture retains its original portable peer."); }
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
    }

    public NemesisPlatformLateralImpl(IOnePagePlatformContext platform) : base(platform)
    {
        ConstructionCount++;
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
    }
}

/// <summary>
/// Exercises optional platform discovery through the maintained type resolver.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; portable-only counterpart for the existing construction scenario.
/// </remarks>
public sealed class Nemesis_PortableOnlyImpl : OnePageMappableImpl { }
