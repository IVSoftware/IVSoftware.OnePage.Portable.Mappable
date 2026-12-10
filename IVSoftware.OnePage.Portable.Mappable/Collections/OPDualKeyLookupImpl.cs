using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.Collections;

/// <summary>
/// Identifies the published XBoundObject lookup as a OnePage lookup.
/// </summary>
/// <remarks>
/// XBoundObject owns both dictionary views and their enumeration. The explicit
/// EnumKeys projection preserves OnePage's existing interface over the SDK key view.
/// </remarks>
public class OPDualKeyLookupImpl : DualKeyLookup, IOnePageDualKeyLookup
{
    IEnumerable<Enum> IOnePageDualKeyLookup.EnumKeys => EnumKeys;
}
