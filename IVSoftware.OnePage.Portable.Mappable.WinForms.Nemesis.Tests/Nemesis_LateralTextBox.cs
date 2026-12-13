using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.WinForms.Nemesis.Tests;

/// <summary>
/// Presents real WinForms text editing with one retained portable identity and text owner.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; concrete native control for the verification bench.
/// - TextChanged enters the existing portable notification path; projections suppress native echoes.
/// </remarks>
public sealed class Nemesis_LateralTextBox : TextBox, IOnePagePlatformContext, INemesis_LateralTextBox
{
    public Nemesis_LateralTextBox()
    {
        ConstructionCount++;
        _attachment = new(this, (sender, e) => PropertyChanged?.Invoke(sender, e));
        _attachment.Attach(new Nemesis_LateralTextBoxImpl(this));
    }

    public Nemesis_LateralTextBox(IOnePagePortableContext portable)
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
    public INemesis_LateralTextBox PortableContext => (INemesis_LateralTextBox)_attachment.PortableContext!;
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
}
