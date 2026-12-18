using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Mappable.Staged;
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

    public IOnePageMappable @base
    {
        get
        {
            if (_impl is null)
            {
                using (this.WithOnDispose(
                    onInit: (sender, e) =>
                    {
                        Framework.FrameworkEventRaised += localOnFrameworkEvent;
                    },
                    onDispose: (sender, e) =>
                    {
                        Framework.FrameworkEventRaised -= localOnFrameworkEvent;
                    }))
                {
                    _impl = new _OPDKLImpl_();
                }
                void localOnFrameworkEvent(object sender, EventArgs eUnk)
                {
                    if (
                        sender is FrameworkEventSender fes
                        && fes.Sender is _OPDKLImpl_
                        && eUnk is InitializingXBAEventArgs e)
                    {
                        switch (fes.EventId)
                        {
                            case FrameworkEvent.InitializingXBA:
                                using (this.SuspendXObjectChanges())
                                {
                                    e.XBA = new XBoundAttribute(
                                        name: nameof(StdOnePageXAttributeName.opdkl),
                                        tag: this,
                                        text: $"[{typeof(OPDualKeyLookupImpl).Name}]");
                                }
                                break;
                        }
                    }
                }
            }
            return _impl;
        }
    }
    IOnePageMappable? _impl = null;

    public Enum OnePageId 
    { 
        get => @base.OnePageId;
        set => @base.OnePageId = value;
    }

    public XElement XOP => @base.XOP;

    public XElement PXOP
    {
        get => @base.PXOP;
        set => @base.PXOP = value;
    }

    public IOnePageDualKeyLookup? DKL => @base.DKL;

    public Type? DerivedOnePageInterface => @base.DerivedOnePageInterface;

    public IOnePagePortableContext PortableContext => @base.PortableContext;

    public IOnePagePlatformContext? PlatformContext => @base.PlatformContext;

    XBoundAttribute IOnePageMappable.XBA => throw new NotImplementedException();

    private class _OPDKLImpl_ : OPMappableImpl
    {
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
