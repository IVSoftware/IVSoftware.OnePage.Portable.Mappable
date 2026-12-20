using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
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
    readonly IOnePageMappable @base = new _base_();

    public Enum OnePageId { get => @base.OnePageId; set => @base.OnePageId = value; }

    public XElement XOP => @base.XOP;

    public XElement PXOP { get => @base.PXOP; set => @base.PXOP = value; }

    public IOnePageDualKeyLookup? DKL => @base.DKL;

    public Type? DerivedOnePageInterface => @base.DerivedOnePageInterface;

    public IOnePagePortableContext PortableContext => @base.PortableContext;

    public IOnePagePlatformContext? PlatformContext => @base.PlatformContext;

    public Task Ready => @base.Ready;

    private class _base_ : OPMappableImpl 
    {
        /// <summary>
        /// Provides a stable default identity allocated once per instance.
        /// </summary>
        /// <remarks>
        /// The property initializer calls Auto() once during construction.
        /// An expression-bodied getter would allocate on every read, changing
        /// OnePageId while its backing field remains null.
        /// </remarks>
        public override Enum DefaultOnePageId { get; } = OPDualKeyLookupID.Create.Auto();
    }

    public event PropertyChangedEventHandler PropertyChanged
    {
        add
        {
            @base.PropertyChanged += value;
        }

        remove
        {
            @base.PropertyChanged -= value;
        }
    }

    public bool Remove(XElement key)
    {
        this.ThrowHard<NotSupportedException>();
        return false;
    }

    public bool Remove(Enum key)
    {
        this.ThrowHard<NotSupportedException>();
        return false;
    }
}
