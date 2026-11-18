using IVSoftware.OnePage.Portable.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests;

/// <summary>
/// Hosts existing portable verification in the resource-ready phase it assumes.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - Pending-resource scenarios establish and restore their own phase explicitly.
/// </remarks>
[TestClass]
public sealed class Nemesis_FrameworkTestHost
{
    private static OnePageFrameworkState originalState;

    [AssemblyInitialize]
    public static void Initialize(TestContext context)
    {
        originalState = Framework.FrameworkState;
        Framework.FrameworkState = OnePageFrameworkState.ResourcesLoaded;
    }

    [AssemblyCleanup]
    public static void Cleanup() => Framework.FrameworkState = originalState;
}
