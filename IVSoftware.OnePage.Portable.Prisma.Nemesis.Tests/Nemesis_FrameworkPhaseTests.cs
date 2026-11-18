using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Prisma.Nemesis.Fixtures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests;

/// <summary>
/// Verifies phase-safe primary selection while preserving both lateral discovery proposals.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
[TestClass]
public sealed class Nemesis_FrameworkPhaseTests
{
    [TestMethod]
    public void PendingResourcesExposeThePlatformProposalWhileSelectingOnlyThePortablePeer()
    {
        var originalState = Framework.FrameworkState;
        var inventory = new[] { typeof(Nemesis_DiscoveredPeer), typeof(Nemesis_DiscoveredPeerImpl) };
        var resolver = new OnePageTypeResolver(() => inventory);
        int previews = 0;
        void localPreview(object? sender, PreviewTypeEventArgs e)
        {
            if (!ReferenceEquals(sender, resolver)) return;
            previews++;
            CollectionAssert.AreEquivalent(inventory, e.Candidates.ToArray());
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeer), e.MostDerivedPlatformType);
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeerImpl), e.MostDerivedPortableType);
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeerImpl), e.BestUI);
        }
        Framework.PreviewType += localPreview;
        try
        {
            Framework.FrameworkState = OnePageFrameworkState.ResourcesPending;
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeerImpl), resolver.Resolve(
                NemesisIdentity.Home, typeof(IOnePageMappable), OnePageLateralPreference.PreferUI));
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeerImpl), resolver.Resolve(
                NemesisIdentity.Home, typeof(IOnePageMappable), OnePageLateralPreference.PreferImpl));
            Assert.AreEqual(2, previews);
        }
        finally
        {
            Framework.PreviewType -= localPreview;
            Framework.FrameworkState = originalState;
        }
    }

    [TestMethod]
    public void ExplicitPlatformPreviewCannotBypassPendingResourcesAndLaterResolutionUsesTheCurrentPhase()
    {
        var originalState = Framework.FrameworkState;
        var resolver = new OnePageTypeResolver(() =>
            [typeof(Nemesis_DiscoveredPeerImpl), typeof(Nemesis_DiscoveredPeer)]);
        int attempts = 0;
        void localForcePlatform(object? sender, PreviewTypeEventArgs e)
        {
            if (!ReferenceEquals(sender, resolver)) return;
            attempts++;
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeer), e.MostDerivedPlatformType);
            e.BestUI = e.MostDerivedPlatformType;
            e.Handled = true;
        }
        try
        {
            Framework.PreviewType += localForcePlatform;
            try
            {
                Framework.FrameworkState = OnePageFrameworkState.ResourcesPending;
                Assert.IsNull(resolver.Resolve(NemesisIdentity.Home, typeof(IOnePageMappable)),
                    "An application preview cannot activate a platform primary before resources become available.");
                Assert.AreEqual(1, attempts);
            }
            finally
            {
                Framework.PreviewType -= localForcePlatform;
            }
            Framework.FrameworkState = OnePageFrameworkState.ResourcesLoaded;
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeer), resolver.Resolve(NemesisIdentity.Home, typeof(IOnePageMappable)));
            Framework.FrameworkState = OnePageFrameworkState.ResourcesPending;
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeerImpl), resolver.Resolve(NemesisIdentity.Home, typeof(IOnePageMappable)));
            Assert.AreEqual(1, attempts, "The phase verification must not retain its global override.");
        }
        finally
        {
            Framework.FrameworkState = originalState;
        }
    }
}
