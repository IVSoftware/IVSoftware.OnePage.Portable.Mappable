using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
namespace IVSoftware.OnePage.Portable.Mappable.WinForms.Nemesis.Tests;

/// <summary>
/// Owns the test button's text and activation count independently of its native control.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; test-only portable behavior paired by the maintained resolver.
/// </remarks>
public sealed class Nemesis_LateralButtonImpl : Nemesis_TextControlImpl, INemesis_LateralButton
{
    public Nemesis_LateralButtonImpl() => ConstructionCount++;
    public Nemesis_LateralButtonImpl(IOnePagePlatformContext platform) : base(platform) => ConstructionCount++;

    public static int ConstructionCount { get; private set; }
    public int ActivationCount { get; private set; }

    public void Activate()
    {
        ActivationCount++;
        OnPropertyChanged(nameof(ActivationCount));
    }
}
