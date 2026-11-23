using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Policies;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Prisma.WinForms.Nemesis.Tests;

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
    public static int ConstructionCount { get; private set; }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public INemesis_LateralButton PortableContext => (INemesis_LateralButton)_attachment.PortableContext!;
    IOnePagePortableContext IOnePageMappable.PortableContext => (IOnePagePortableContext)PortableContext;
    IOnePagePortableContext? IOnePagePlatformContext.PortableContext => _attachment.PortableContext;
    public IOnePagePlatformContext PlatformContext => this;
    public XElement XOP => PortableContext.XOP;
    public DualKeyLookup? DKL => PortableContext.DKL;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Enum OnePageId => PortableContext.OnePageId;
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public XElement PXOP => PortableContext.PXOP;
    public event PropertyChangedEventHandler? PropertyChanged;

    IOnePagePortableContext? IOnePageLateral.PortableContext
    {
        get => _attachment.PortableContext;
        set => _attachment.Attach(value);
    }

    IOnePagePlatformContext? IOnePageLateral.PlatformContext
    {
        get => this;
        set { if (!ReferenceEquals(value, this)) this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation); }
    }

    void IOnePagePlatformContext.OnPortablePropertyChanged(object? sender, PortablePropertyChangedEventArgs e)
        => _attachment.OnPortableChanged(sender, e);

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
