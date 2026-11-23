namespace IVSoftware.OnePage.Portable.Prisma.WinForms.Nemesis.Tests;

/// <summary>
/// Owns the test button's text and activation count independently of its native control.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; test-only portable behavior paired by the maintained resolver.
/// </remarks>
public sealed class Nemesis_LateralButtonImpl : Nemesis_TextControlImpl, INemesis_LateralButton
{
    public Nemesis_LateralButtonImpl()
    {
        ConstructionCount++;
        DiscoverPlatform();
    }
    public Nemesis_LateralButtonImpl(IOnePagePlatformContext platform) : base(platform) => ConstructionCount++;

    public static int ConstructionCount { get; private set; }
    public int ActivationCount { get; private set; }

    public void Activate()
    {
        ActivationCount++;
        OnPropertyChanged(nameof(ActivationCount));
    }
}
