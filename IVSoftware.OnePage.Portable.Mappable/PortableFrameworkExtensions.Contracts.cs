using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class PortableFrameworkExtensions
{
    /// <summary>
    /// Routes contract-facing audit requests to the existing lookup audit owner.
    /// </summary>
    public static void StartOrRestartDLKAuditWDT(this IOnePageDualKeyLookup? lookup)
        => (lookup as DualKeyLookup).StartOrRestartDLKAuditWDT();
}
