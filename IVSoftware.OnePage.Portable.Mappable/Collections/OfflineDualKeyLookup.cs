using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.Collections
{
    /// <summary>
    /// Holds temporary mappings until an XOP joins its framework lookup.
    /// </summary>
    /// <remarks>
    /// Values written during XOP creation transfer to the main DKL on admission;
    /// the offline binding can then be discarded.
    /// </remarks>
    public class OfflineDualKeyLookup : OPDualKeyLookupImpl { }
}
