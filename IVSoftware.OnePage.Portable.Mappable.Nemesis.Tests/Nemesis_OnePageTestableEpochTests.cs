using IVSoftware.Portable.Disposable;
using static IVSoftware.Portable.Disposable.TestableEpochExtensions;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Verifies shared test IDs, coordinated resets and isolation from ordinary allocation.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis. The upstream test epoch is process-wide.
/// </remarks>
[TestClass, DoNotParallelize]
public sealed class Nemesis_OnePageTestableEpochTests
{
    private enum ButtonId { Create }
    private enum ViewId { Create }
    private const uint Seed = 0x10000000;

    [TestMethod]
    public void ResetRestartsAllSequencesWithoutAdvancingOrdinaryIds()
    {
        uint before = Framework.GetAutoIncrementUINT();
        using (var te = this.OnePageTestableEpoch())
        {
            Assert.AreEqual(GuidReset, Guid.Empty.WithTestability());
            Assert.AreEqual(UtcReset, DateTimeOffset.MinValue.WithTestability());
            Assert.AreEqual(Seed, Framework.GetAutoIncrementUINT());
            Assert.AreEqual(Seed + 1, Convert.ToUInt32(ButtonId.Create.Auto()));
            Assert.AreEqual(Seed + 2, Convert.ToUInt32(ViewId.Create.Auto()));

            te.ResetEpoch();
            Assert.AreEqual(GuidReset, Guid.Empty.WithTestability());
            Assert.AreEqual(UtcReset, DateTimeOffset.MinValue.WithTestability());
            Assert.AreEqual(Seed, Convert.ToUInt32(ViewId.Create.Auto()));
            Assert.AreEqual(Seed + 1, Framework.GetAutoIncrementUINT());

            te.ResetEpoch();
            te.ResetEpoch();
            Assert.AreEqual(Seed, Framework.GetAutoIncrementUINT());
        }
        Assert.AreEqual(unchecked(before + 1), Framework.GetAutoIncrementUINT());
    }

    [TestMethod]
    public void OnlyTheActiveHandleCanResetTheSession()
    {
        using var previous = this.OnePageTestableEpoch();
        Assert.AreEqual(Seed, Framework.GetAutoIncrementUINT());
        previous.Dispose();

        using var current = this.OnePageTestableEpoch();
        Assert.AreEqual(Seed, Framework.GetAutoIncrementUINT());
        previous.Dispose();
        Assert.ThrowsExactly<ObjectDisposedException>(() => previous.ResetEpoch());
        Assert.ThrowsExactly<InvalidOperationException>(() => this.OnePageTestableEpoch());
        Assert.AreEqual(Seed + 1, Framework.GetAutoIncrementUINT());
    }

    [TestMethod]
    public void OrdinaryTestableEpochLeavesOnePageAllocationAlone()
    {
        uint before = Framework.GetAutoIncrementUINT();
        using var te = this.TestableEpoch();
        Assert.AreEqual(unchecked(before + 1), Framework.GetAutoIncrementUINT());
        te.ResetEpoch();
        Assert.AreEqual(unchecked(before + 2), Framework.GetAutoIncrementUINT());
    }
}
