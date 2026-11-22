using System.ComponentModel;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Policies;
using IVSoftware.Portable.Common.Exceptions;

namespace IVSoftware.OnePage.Portable.Prisma.WinForms.Nemesis.Tests;

/// <summary>
/// Connects a real WinForms control to its portable peer without creating a second mappable owner.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; test-only native adapter plumbing shared by the two controls.
/// - Native controls cannot inherit OnePageLateralImpl; identity is delegated to the retained peer.
/// - Replacement retires the native subscription on the owner's PlatformContext notification.
/// - All control operations are synchronous on the bench's STA thread; no dispatcher is claimed.
/// </remarks>
internal sealed class Nemesis_WinFormsAttachment : IDisposable
{
    private readonly Control _control;
    private readonly IOnePagePlatformContext _platform;
    private readonly Action<object?, PropertyChangedEventArgs> _publish;
    private bool _projecting;

    public Nemesis_WinFormsAttachment(Control control, Action<object?, PropertyChangedEventArgs> publish)
    {
        _control = control;
        _platform = (IOnePagePlatformContext)control;
        _publish = publish;
    }

    public IOnePagePortableContext? PortableContext { get; private set; }

    public void DiscoverPortable(Enum opid)
    {
        var proposed = Framework.OnePageTypeResolver.Resolve(opid, _control.GetType());
        var constructor = proposed.BestImpl?.GetConstructor([typeof(IOnePagePlatformContext)])
            ?? throw new InvalidOperationException("The bench requires a portable-context constructor for the native adapter.");
        var portable = (IOnePagePortableContext)constructor.Invoke([_platform]);
        Attach(portable);
    }

    public void Attach(IOnePagePortableContext? portable)
    {
        if (ReferenceEquals(PortableContext, portable)) return;
        if (portable is null || PortableContext is not null)
        {
            _platform.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
            return;
        }

        PortableContext = portable;
        portable.PropertyChanged += OnPortableChanged;
        ((IOnePageLateral)portable).PlatformContext = _platform;
        ProjectText();
    }

    public void NativeTextChanged()
    {
        if (!_projecting)
            _publish(_control, new PropertyChangedEventArgs(nameof(Control.Text)));
    }

    private void OnPortableChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!ReferenceEquals(PortableContext!.PlatformContext, _platform))
        {
            Dispose();
            return;
        }
        if (e is PlatformPropertyChangedEventArgs) return;
        if (e.PropertyName == nameof(Control.Text)) ProjectText();
        _publish(sender, e as PortablePropertyChangedEventArgs ?? new PortablePropertyChangedEventArgs(sender, e.PropertyName));
    }

    private void ProjectText()
    {
        if (PortableContext is not INemesis_TextControl portable) return;
        _projecting = true;
        try
        {
            _control.Text = portable.Text;
        }
        finally
        {
            _projecting = false;
        }
    }

    public void Dispose()
    {
        if (PortableContext is { } portable)
            portable.PropertyChanged -= OnPortableChanged;
    }
}
