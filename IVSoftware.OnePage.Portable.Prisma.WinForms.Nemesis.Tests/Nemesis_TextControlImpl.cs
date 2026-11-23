using System.ComponentModel;
using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.StdImpl;

namespace IVSoftware.OnePage.Portable.Prisma.WinForms.Nemesis.Tests;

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
public abstract class Nemesis_TextControlImpl : OnePageMappableImpl, INemesis_TextControl
{
    protected Nemesis_TextControlImpl()
    {
        ((IOnePageLateral)this).PortableContext = this;
    }

    protected Nemesis_TextControlImpl(IOnePagePlatformContext platform) : base(platform)
    {
        ((IOnePageLateral)this).PortableContext = this;
    }

    protected void DiscoverPlatform()
    {
        var platformType = Framework.OnePageTypeResolver.Resolve(OnePageId, GetType()).BestUI;
        if (platformType is null)
            return;

        var constructor = platformType.GetConstructor([typeof(IOnePagePortableContext)])
            ?? throw new MissingMethodException(platformType.FullName, ".ctor(IOnePagePortableContext)");
        constructor.Invoke([this]);
    }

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
