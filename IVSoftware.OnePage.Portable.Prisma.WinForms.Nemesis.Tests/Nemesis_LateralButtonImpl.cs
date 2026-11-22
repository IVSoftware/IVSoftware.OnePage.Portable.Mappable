using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.StdImpl;

namespace IVSoftware.OnePage.Portable.Prisma.WinForms.Nemesis.Tests;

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
    public Nemesis_LateralButtonImpl(OnePageMappableImpl owner) : base(owner) => ConstructionCount++;

    public static int ConstructionCount { get; private set; }
    public int ActivationCount { get; private set; }

    public void Activate()
    {
        ActivationCount++;
        OnPropertyChanged(nameof(ActivationCount));
    }

    protected override void OnIdentityInitializing(InitializingIdentityEventArgs e)
    {
        e.OnePageId = Nemesis_BenchId.Button;
        base.OnIdentityInitializing(e);
    }
}
