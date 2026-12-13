using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
namespace IVSoftware.OnePage.Portable.Mappable.WinForms.Nemesis.Tests;

/// <summary>
/// Owns portable entry text and the model identity projected by its native control.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; test-only portable behavior paired by the maintained resolver.
/// </remarks>
public sealed class Nemesis_LateralTextBoxImpl : Nemesis_TextControlImpl, INemesis_LateralTextBox
{
    public Nemesis_LateralTextBoxImpl() => ConstructionCount++;
    public Nemesis_LateralTextBoxImpl(IOnePagePlatformContext platform) : base(platform) => ConstructionCount++;

    public static int ConstructionCount { get; private set; }
}
