using IVSoftware.OnePage.Portable.Interface.Framework;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Collections;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using SQLite;

namespace IVSoftware.OnePage.Portable.Mappable;

[Auto(false)]
public enum OPTabImplId { Primary }

/// <summary>
/// Anchors an independent OnePageId lookup on the tab's self-bound node.
/// </summary>
public sealed class OPTabImpl : OPMappableImpl, IOnePageTab
{
    /// <summary>
    /// Makes the tab lookup discoverable by descendants before model admission.
    /// </summary>
    public OPTabImpl()
    {
        XOP.SetBoundAttributeValue(DKL, StdOnePageXAttributeName.opdkl);
    }

    /// <summary>
    /// Retains this tab's lookup for its entire lifetime.
    /// </summary>
    public override IOnePageDualKeyLookup DKL => _lookup;
    private readonly IOnePageDualKeyLookup _lookup = new OPDualKeyLookupImpl();
}
