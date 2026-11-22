using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.StdImpl;

namespace IVSoftware.OnePage.Portable.Prisma.WinForms.Nemesis.Tests;

/// <summary>
/// Owns portable entry text and the entry's declared OnePage identity.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; test-only portable behavior paired by the maintained resolver.
/// </remarks>
public sealed class Nemesis_LateralTextBoxImpl : Nemesis_TextControlImpl, INemesis_LateralTextBox
{
    public Nemesis_LateralTextBoxImpl() => ConstructionCount++;
    public Nemesis_LateralTextBoxImpl(IOnePagePlatformContext platform) : base(platform) => ConstructionCount++;
    public Nemesis_LateralTextBoxImpl(OnePageMappableImpl owner) : base(owner) => ConstructionCount++;

    public static int ConstructionCount { get; private set; }

    protected override void OnIdentityInitializing(InitializingIdentityEventArgs e)
    {
        e.OnePageId = Nemesis_BenchId.Entry;
        base.OnIdentityInitializing(e);
    }
}
