using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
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
    public IOnePageMappable @base
    {
        get
        {
            if (_impl is null)
            {
                _impl = new _OPDKLImpl_(this);
            }
            return _impl;
        }
    }
    IOnePageMappable? _impl = null;

    public Enum OnePageId { get => @base.OnePageId; set => @base.OnePageId = value; }

    public XBoundAttribute XBA => @base.XBA;

    public XElement XOP => @base.XOP;

    public XElement PXOP { get => @base.PXOP; set => @base.PXOP = value; }

    public IOnePageDualKeyLookup? DKL => @base.DKL;

    public Type? DerivedOnePageInterface => @base.DerivedOnePageInterface;

    public IOnePagePortableContext PortableContext => @base.PortableContext;

    public IOnePagePlatformContext? PlatformContext => @base.PlatformContext;

    private class _OPDKLImpl_ : OPMappableImpl 
    {
        static _OPDKLImpl_()
        {
            Framework.FrameworkEventRaised += localOnFrameworkEvent;

            void localOnFrameworkEvent(object sender, EventArgs e)
            {
                throw new NotImplementedException();
            }
        }

        public _OPDKLImpl_(IOnePageMappable owner)
        {
            _host = owner;
            //var text = $"[{owner.GetType().Name}]";
            //XOP.RenameAttribute(
            //XBA.Name.LocalName,
            //nameof(StdOnePageXAttributeName.opdkl));

            //var xba = XBA;
            //xba.Tag = owner;
            //xba.Value = $"[{owner.GetType().Name}]";
        }
        IOnePageMappable _host { get; }

        public override Enum DefaultOnePageId => OPDualKeyLookupID.Create.Auto();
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
}
