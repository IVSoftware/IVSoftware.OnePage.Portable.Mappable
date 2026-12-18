using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.Portable.Xml.Linq;
using System.ComponentModel;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.Collections;

public enum OPDualKeyLookupID {  Create, }
/// <summary>
/// Identifies the published XBoundObject lookup as a OnePage lookup.
/// </summary>
/// <remarks>
/// XBoundObject owns both dictionary views and their enumeration. The explicit
/// EnumKeys projection preserves OnePage's existing interface over the SDK key view.
/// </remarks>
public class OPDualKeyLookupImpl 
    : DualKeyLookup
    , IOnePageDualKeyLookup
    , IOnePageMappable
{
    IEnumerable<Enum> IOnePageDualKeyLookup.EnumKeys => EnumKeys;

    public Enum OnePageId { get => _impl.OnePageId; set => _impl.OnePageId = value; }

    public XBoundAttribute XBA => _impl.XBA;

    public XElement XOP => _impl.XOP;

    public XElement PXOP { get => _impl.PXOP; set => _impl.PXOP = value; }

    public IOnePageDualKeyLookup? DKL => _impl.DKL;

    public Type? DerivedOnePageInterface => _impl.DerivedOnePageInterface;

    public IOnePagePortableContext PortableContext => _impl.PortableContext;

    public IOnePagePlatformContext? PlatformContext => _impl.PlatformContext;

    private class OPDKLImpl : OPMappableImpl 
    {
        public override Enum DefaultOnePageId => OPDualKeyLookupID.Create.Auto();
    }
    private readonly IOnePageMappable _impl = new OPDKLImpl();

    public event PropertyChangedEventHandler PropertyChanged
    {
        add
        {
            _impl.PropertyChanged += value;
        }

        remove
        {
            _impl.PropertyChanged -= value;
        }
    }
}
