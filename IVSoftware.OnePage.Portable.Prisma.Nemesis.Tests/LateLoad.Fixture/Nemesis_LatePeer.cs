using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Laterals;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.LateLoad;

/// <summary>
/// Supplies a real portable implementation first loaded after Common discovery is warm.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
public sealed class Nemesis_LatePeerImpl : OnePageMappableImpl { }

/// <summary>
/// Supplies the matching platform contract without a test-host or native dependency.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
public sealed class Nemesis_LatePeer : IOnePagePlatformContext
{
    public Nemesis_LatePeer(IOnePagePortableContext portable) => PortableContext = portable;
    public IOnePagePortableContext PortableContext { get; }
    public IOnePagePlatformContext PlatformContext => this;
    public Enum OnePageId { get => PortableContext.OnePageId; set => PortableContext.OnePageId = value; }
    public XElement XOP => PortableContext.XOP;
    public XElement PXOP { get => PortableContext.PXOP; set => PortableContext.PXOP = value; }
    public DualKeyLookup? DKL => PortableContext.DKL;
    public void OnFrameworkAddedXOP(DualKeyLookup? lookup) => PortableContext.OnFrameworkAddedXOP(lookup);
    public event PropertyChangedEventHandler? PropertyChanged;
    public void Publish(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
