using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable.Policies;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using System.ComponentModel;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.Portable.Common.Exceptions;

namespace IVSoftware.OnePage.Portable.Mappable.WinForms.Nemesis.Tests;

/// <summary>
/// Connects a real WinForms control to its portable peer without creating a second mappable owner.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; test-only native adapter plumbing shared by the two controls.
/// - The portable implementation owns the subscriptions. The control applies portable changes.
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

    public void Attach(IOnePagePortableContext? portable)
    {
        if (ReferenceEquals(PortableContext, portable)) return;
        if (portable is null || PortableContext is not null ||
            (portable.PlatformContext is { } platform && !ReferenceEquals(platform, _platform)))
        {
            _platform.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
            return;
        }

        PortableContext = portable;
        PortableContext.PlatformContext = _platform;
        PortableContext.PropertyChanged += OnPeerChanged;
        ProjectText();
    }

    public void NativeTextChanged()
    {
        if (!_projecting && PortableContext is Nemesis_TextControlImpl portable)
        {
            using var authority = portable.PCIAuthorities[nameof(Control.Text)].RequestAuthority(Provenance.Native);
            portable.AcceptNativeText(_control.Text);
            _publish(_control, new PlatformPropertyChangedEventArgs(_control, nameof(Control.Text)));
        }
    }

    private void OnPeerChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (ReferenceEquals(sender, PortableContext) && e is PortablePropertyChangedEventArgs portable)
            OnPortableChanged(sender, portable);
    }

    public void Dispose()
    {
        if (PortableContext is not null)
            PortableContext.PropertyChanged -= OnPeerChanged;
    }

    public void OnPortableChanged(object? sender, PortablePropertyChangedEventArgs e)
    {
        if (PortableContext is null || _control.IsDisposed)
            return;
        if (e.PropertyName == nameof(Control.Text)) ProjectText();
        _publish(sender, e);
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
}
