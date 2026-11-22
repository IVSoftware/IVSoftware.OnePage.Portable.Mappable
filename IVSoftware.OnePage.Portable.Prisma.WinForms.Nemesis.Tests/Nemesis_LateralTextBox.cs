using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Policies;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Prisma.WinForms.Nemesis.Tests;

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
        _attachment.DiscoverPortable(Nemesis_BenchId.Entry);
    }

    public Nemesis_LateralTextBox(IOnePagePortableContext portable)
    {
        ConstructionCount++;
        _attachment = new(this, (sender, e) => PropertyChanged?.Invoke(sender, e));
        _attachment.Attach(portable);
    }

    private readonly Nemesis_WinFormsAttachment _attachment;
    public static int ConstructionCount { get; private set; }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IOnePagePortableContext? PortableContext => _attachment.PortableContext;
    public IOnePagePlatformContext PlatformContext => this;
    public XElement XOP => PortableContext!.XOP;
    public DualKeyLookup? DKL => PortableContext!.DKL;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Enum OnePageId { get => PortableContext!.OnePageId; set => PortableContext!.OnePageId = value; }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public XElement PXOP { get => PortableContext!.PXOP; set => PortableContext!.PXOP = value; }
    public event PropertyChangedEventHandler? PropertyChanged;

    IOnePagePortableContext? IOnePageLateral.PortableContext
    {
        get => PortableContext;
        set => _attachment.Attach(value);
    }

    IOnePagePlatformContext? IOnePageLateral.PlatformContext
    {
        get => this;
        set { if (!ReferenceEquals(value, this)) this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation); }
    }

    void IOnePageLateral.RaisePortablePropertyChanged(PlatformPropertyChangedEventArgs e)
        => ((IOnePageLateral)PortableContext!).RaisePortablePropertyChanged(e);

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        _attachment?.NativeTextChanged();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _attachment?.Dispose();
        base.Dispose(disposing);
    }
}
