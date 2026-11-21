using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.StdImpl;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests;

/// <summary>
/// Nemesis-generated reusable platform lateral retaining the real portable context and original binding.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - The public portable-context constructor supports the real framework construction seam.
/// - It binds the supplied portable object and leaves platform attachment to the caller.
/// - No portable counterpart, alternate identity, or replacement XOP is manufactured here.
/// </remarks>
public sealed class NemesisPlatformLateral : IOnePagePlatformContext
{
    private readonly IOnePagePortableContext _portable;
    public static int ConstructionCount { get; private set; }

    public NemesisPlatformLateral(IOnePagePortableContext portable)
    {
        _portable = portable;
        ConstructionCount++;
        OriginalXop = portable.XOP;
        var existing = OriginalXop.ReverseLookupXBA(portable);
        if (existing is null)
        {
            OriginalXop.SetBoundAttributeValue(portable, "peer");
            existing = (XBoundAttribute)OriginalXop.Attribute("peer")!;
        }
        OriginalBinding = existing;
        OriginalTag = existing.Tag;
    }

    public XElement OriginalXop { get; }
    public XBoundAttribute OriginalBinding { get; }
    public object OriginalTag { get; }
    public Enum OnePageId { get => _portable.OnePageId; set => _portable.OnePageId = value; }
    public XElement XOP => _portable.XOP;
    public XElement PXOP { get => _portable.PXOP; set => _portable.PXOP = value; }
    public DualKeyLookup? DKL => _portable.DKL;
    public IOnePagePortableContext PortableContext => _portable;
    public IOnePagePlatformContext PlatformContext => this;
    public event PropertyChangedEventHandler? PropertyChanged;
    public void Emit(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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
    public NemesisPlatformLateralImpl() => ConstructionCount++;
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
    public NemesisPreviewSuppliedImpl() => ConstructionCount++;
}
