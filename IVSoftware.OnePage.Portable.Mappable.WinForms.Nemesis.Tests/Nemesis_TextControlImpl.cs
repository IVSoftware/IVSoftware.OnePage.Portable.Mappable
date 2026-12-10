using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using System.ComponentModel;
using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Events;

namespace IVSoftware.OnePage.Portable.Mappable.WinForms.Nemesis.Tests;

[OnePageDerivedType(false)]
public interface INemesis_TextControl : IOnePageMappable
{
    string Text { get; set; }
}

public interface INemesis_LateralButton : INemesis_TextControl { }
public interface INemesis_LateralTextBox : INemesis_TextControl { }

/// <summary>
/// Owns portable text state while the native lateral projects and reports its Text property.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; test-only peers for the native WinForms verification bench.
/// - Property copying belongs to this component and its adapter, not OnePage's notification layer.
/// </remarks>
public abstract class Nemesis_TextControlImpl : OPMappableImpl, INemesis_TextControl
{
    protected Nemesis_TextControlImpl() { }

    protected Nemesis_TextControlImpl(IOnePagePlatformContext platform) : base(platform) { }

    public string Text
    {
        get => _text;
        set
        {
            if (_text != value)
            {
                _text = value;
                OnPropertyChanged();
            }
        }
    }
    private string _text = string.Empty;

    protected override void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e is PlatformPropertyChangedEventArgs && e.PropertyName == nameof(Text)
            && PlatformContext is INemesis_TextControl native)
            _text = native.Text;

        base.OnPropertyChanged(sender, e);
    }

}
