using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

public interface INemesisPlatformLateral : IOnePageMappable { }

/// <summary>
/// Nemesis-generated platform lateral retaining the real portable context in either construction direction.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - The public portable-context constructor supports the real framework construction seam.
/// - The platform-first constructor directly creates the known portable type.
/// - The portable-first constructor attaches the supplied counterpart and preserves its XOP.
/// - One subscription forwards portable changes only while this is the retained owner's current platform peer.
/// </remarks>
public sealed class NemesisPlatformLateral : IOnePagePlatformContext, INemesisPlatformLateral
{
    private readonly OPMappableImpl _portable;
    public static int ConstructionCount { get; private set; }

    public NemesisPlatformLateral()
    {
        ConstructionCount++;
        _portable = new NemesisPlatformLateralImpl(this);
        _portable.PropertyChanged += OnPortablePropertyChanged;
    }

    public NemesisPlatformLateral(IOnePagePortableContext portable)
    {
        ConstructionCount++;
        _portable = (OPMappableImpl)portable;
        _portable.PropertyChanged += OnPortablePropertyChanged;
        portable.PlatformContext = this;
    }

    public Enum OnePageId
    {
        get => _portable.OnePageId;
        set => _portable.OnePageId = value;
    }
    public XElement XOP => _portable.XOP;
    public IVSoftware.Portable.Xml.Linq.XBoundAttribute XBA => _portable.XBA;
    public Type? DerivedOnePageInterface => _portable.DerivedOnePageInterface;
    public event EventHandler? PlatformComponentCreated { add { } remove { } }
    public XElement PXOP
    {
        get => _portable.PXOP;
        set => _portable.PXOP = value;
    }
    public IOnePageDualKeyLookup? DKL => _portable.DKL;
    public OPMappableImpl PortableContext => _portable;
    IOnePagePortableContext IOnePageMappable.PortableContext => _portable;
    public IOnePagePlatformContext PlatformContext => this;
    IOnePagePortableContext? IOnePagePlatformContext.PortableContext
    {
        get => _portable;
        set { if (!ReferenceEquals(value, _portable)) throw new InvalidOperationException("The fixture retains its original portable peer."); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public void Emit(string propertyName) => PropertyChanged?.Invoke(this, new PlatformPropertyChangedEventArgs(this, propertyName));

    private void OnPortablePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!ReferenceEquals(_portable.PlatformContext, this) || !ReferenceEquals(sender, _portable)) return;

        switch (e)
        {
            case PlatformPropertyChangedEventArgs:
                break;
            case PortablePropertyChangedEventArgs:
                PropertyChanged?.Invoke(sender, e);
                break;
            default:
                PropertyChanged?.Invoke(sender, new PortablePropertyChangedEventArgs(sender, e));
                break;
        }
    }
}

/// <summary>
/// Nemesis-generated portable counterpart conventionally paired with NemesisPlatformLateral.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
public sealed class NemesisPlatformLateralImpl : OPMappableImpl, INemesisPlatformLateral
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
public sealed class NemesisPreviewSuppliedImpl : OPMappableImpl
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
public sealed class Nemesis_PortableOnlyImpl : OPMappableImpl { }
