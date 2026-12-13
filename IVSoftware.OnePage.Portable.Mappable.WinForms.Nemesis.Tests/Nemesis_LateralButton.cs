using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.WinForms.Nemesis.Tests;

/// <summary>
/// Presents a real WinForms Button while its retained portable peer owns OnePage identity and behavior.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; concrete native control for the verification bench.
/// - The application BindingContext remains the inherited WinForms property.
/// </remarks>
public sealed class Nemesis_LateralButton : Button, IOnePagePlatformContext, INemesis_LateralButton
{
    public Nemesis_LateralButton()
    {
        ConstructionCount++;
        _attachment = new(this, (sender, e) => PropertyChanged?.Invoke(sender, e));
        _attachment.Attach(new Nemesis_LateralButtonImpl(this));
    }

    public Nemesis_LateralButton(IOnePagePortableContext portable)
    {
        ConstructionCount++;
        _attachment = new(this, (sender, e) => PropertyChanged?.Invoke(sender, e));
        _attachment.Attach(portable);
    }

    private readonly Nemesis_WinFormsAttachment _attachment;

    protected override void Dispose(bool disposing)
    {
        if (disposing) _attachment?.Dispose();
        base.Dispose(disposing);
    }
    public static int ConstructionCount { get; private set; }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public INemesis_LateralButton PortableContext => (INemesis_LateralButton)_attachment.PortableContext!;
    IOnePagePortableContext IOnePageMappable.PortableContext => (IOnePagePortableContext)PortableContext;
    public IOnePagePlatformContext PlatformContext => this;
    public XElement XOP => PortableContext.XOP;
    public IVSoftware.Portable.Xml.Linq.XBoundAttribute XBA => PortableContext.XBA;
    public Type? DerivedOnePageInterface => PortableContext.DerivedOnePageInterface;
    public event EventHandler? PlatformComponentCreated;

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        PlatformComponentCreated?.Invoke(this, e);
    }
    public IOnePageDualKeyLookup? DKL => PortableContext.DKL;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Enum OnePageId
    {
        get => PortableContext.OnePageId;
        set => PortableContext.OnePageId = value;
    }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public XElement PXOP
    {
        get => PortableContext.PXOP;
        set => PortableContext.PXOP = value;
    }
    public event PropertyChangedEventHandler? PropertyChanged;

    IOnePagePortableContext? IOnePagePlatformContext.PortableContext
    {
        get => _attachment.PortableContext;
        set => _attachment.Attach(value);
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        _attachment?.NativeTextChanged();
    }

    protected override void OnClick(EventArgs e)
    {
        if (PortableContext is Nemesis_LateralButtonImpl portable) portable.Activate();
        base.OnClick(e);
    }
}
