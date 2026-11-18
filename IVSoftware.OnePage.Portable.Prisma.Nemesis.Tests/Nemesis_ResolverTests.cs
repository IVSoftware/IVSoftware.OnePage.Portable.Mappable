using System.ComponentModel;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Prisma.Nemesis.Fixtures;
using IVSoftware.OnePage.Portable.Prisma.Nemesis.ResolverFixtures;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using HintLeft = IVSoftware.OnePage.Portable.Prisma.Nemesis.ResolverFixtures.Left.Nemesis_SharedSplash;
using HintRight = IVSoftware.OnePage.Portable.Prisma.Nemesis.ResolverFixtures.Right.Nemesis_SharedSplash;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests;

/// <summary>
/// Verifies interface-first representation discovery, ordered hints and application-wide preview ownership.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
[TestClass]
public sealed class Nemesis_ResolverTests
{
    [TestMethod]
    public void StaticFrameworkEntryDiscoversTheUniqueArbitraryNameAndRaisesOneApplicationPreview()
    {
        int previewCalls = 0;
        PreviewTypeEventArgs? observed = null;
        void localPreview(object? sender, PreviewTypeEventArgs e)
        {
            if (e.ContractType == typeof(INemesis_StaticEntryContract))
            {
                previewCalls++;
                observed = e;
                Assert.AreEqual((Enum)Nemesis_ResolverIdentity.Splash, e.OnePageId);
                CollectionAssert.AreEqual(new[] { typeof(Nemesis_ArbitraryStaticRepresentation) }, e.Candidates.ToArray());
                Assert.AreEqual(typeof(Nemesis_ArbitraryStaticRepresentation), e.BestUI);
            }
        }
        Framework.PreviewType += localPreview;
        try
        {
            Assert.AreEqual(typeof(Nemesis_ArbitraryStaticRepresentation), Framework.OnePageTypeResolver.Resolve(
                Nemesis_ResolverIdentity.Splash, typeof(INemesis_StaticEntryContract)));
            Assert.IsNotNull(observed);
            Assert.AreEqual(1, previewCalls, "The static entry point must raise one application-wide preview.");
        }
        finally
        {
            Framework.PreviewType -= localPreview;
        }
        Assert.AreEqual(typeof(Nemesis_ArbitraryStaticRepresentation), Framework.OnePageTypeResolver.Resolve(
            Nemesis_ResolverIdentity.Splash, typeof(INemesis_StaticEntryContract)));
        Assert.AreEqual(1, previewCalls, "The application hook must be detached after the verification lifetime.");
    }

    [TestMethod]
    public void InterfaceDiscoveryIgnoresNamesAndReevaluatesTheSameResolversInventory()
    {
        Type[] inventory = [typeof(StartupSplash)];
        int discoveries = 0;
        var resolver = new OnePageTypeResolver(() => { discoveries++; return inventory; });

        Assert.AreEqual(typeof(StartupSplash), resolver.Resolve(Nemesis_ResolverIdentity.Splash,
            typeof(IOnePageStartupSplash)));
        inventory = [typeof(StartupSplash), typeof(Nemesis_UnnamedSplash)];
        Assert.AreEqual(typeof(Nemesis_UnnamedSplash), resolver.Resolve(Nemesis_ResolverIdentity.Splash,
            typeof(IOnePageStartupSplash)));
        Array.Reverse(inventory);
        Assert.AreEqual(typeof(Nemesis_UnnamedSplash), resolver.Resolve(Nemesis_ResolverIdentity.Splash,
            typeof(IOnePageStartupSplash)));
        Assert.AreEqual(3, discoveries, "A previous winner must not replace the maintained inventory on later requests.");

        foreach (var order in new[]
        {
            new[] { typeof(StartupSplash), typeof(Nemesis_RivalSplash) },
            new[] { typeof(Nemesis_RivalSplash), typeof(StartupSplash) },
        })
        {
            var ambiguous = new OnePageTypeResolver(() => order);
            Assert.IsNull(ambiguous.Resolve(Nemesis_ResolverIdentity.Splash, typeof(IOnePageStartupSplash)));
            Assert.IsNull(ambiguous.Resolve(Nemesis_ResolverIdentity.Splash, typeof(IOnePageStartupSplash),
                OnePageLateralPreference.PreferImpl), "An arbitrary preference must not choose between nonlateral branches.");
        }
    }

    [TestMethod]
    public void LateralPreferenceRequiresOnePlatformAndOnePortableBranchAfterDerivation()
    {
        var pair = new[]
        {
            typeof(Nemesis_DiscoveredPeerImpl), typeof(Nemesis_DiscoveredPeer),
            typeof(Nemesis_DiscoveredPeerDescendant),
        };
        foreach (bool reverse in new[] { false, true })
        {
            var inventory = reverse ? pair.Reverse().ToArray() : pair;
            var resolver = new OnePageTypeResolver(() => inventory);
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeerDescendant),
                resolver.Resolve(Nemesis_ResolverIdentity.Splash, typeof(IOnePageMappable)));
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeerDescendant),
                resolver.Resolve(Nemesis_ResolverIdentity.Splash, typeof(IOnePageMappable), OnePageLateralPreference.PreferUI));
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeerImpl),
                resolver.Resolve(Nemesis_ResolverIdentity.Splash, typeof(IOnePageMappable), OnePageLateralPreference.PreferImpl));
        }

        var ambiguities = new[]
        {
            new[] { typeof(Nemesis_HeadlessImpl), typeof(Nemesis_DeclaredImpl) },
            new[] { typeof(Nemesis_DiscoveredPeer), typeof(Nemesis_ManualPlatform) },
            new[] { typeof(Nemesis_DiscoveredPeer), typeof(Nemesis_DiscoveredPeerImpl), typeof(Nemesis_HeadlessImpl) },
        };
        foreach (var inventory in ambiguities)
        foreach (var preference in new[] { OnePageLateralPreference.PreferUI, OnePageLateralPreference.PreferImpl })
        {
            Assert.IsNull(new OnePageTypeResolver(() => inventory).Resolve(
                Nemesis_ResolverIdentity.Splash, typeof(IOnePageMappable), preference));
            Assert.IsNull(new OnePageTypeResolver(() => inventory.Reverse()).Resolve(
                Nemesis_ResolverIdentity.Splash, typeof(IOnePageMappable), preference));
        }
    }

    [TestMethod]
    public void OrderedHintsSkipMissingAndAmbiguousNamesBeforeContractFallback()
    {
        var duplicates = new[] { typeof(HintLeft), typeof(HintRight) };
        foreach (bool reverse in new[] { false, true })
        {
            var inventory = reverse ? duplicates.Reverse().ToArray() : duplicates;
            var resolver = new OnePageTypeResolver(() => inventory);
            resolver.PreviewType += (_, e) => CollectionAssert.AreEquivalent(inventory, e.Candidates.ToArray(),
                "An explicit hint must not hide another compatible candidate from the application preview.");
            Assert.AreEqual(typeof(HintRight), resolver.Resolve(Nemesis_OrderedHintIdentity.Splash,
                typeof(IOnePageStartupSplash)));
        }

        var classResolver = new OnePageTypeResolver(() =>
            [typeof(Nemesis_ClassFallback), typeof(Nemesis_ClassAlternative)]);
        Assert.AreEqual(typeof(Nemesis_ClassFallback), classResolver.Resolve(
            Nemesis_ResolverIdentity.Splash, typeof(Nemesis_HintedAnchor)));
        Assert.AreEqual(typeof(Nemesis_ClassAlternative), classResolver.Resolve(
            Nemesis_OverrideHintIdentity.Splash, typeof(Nemesis_HintedAnchor)),
            "The OPID enum's ordered hints take priority over the supplied class's hints.");
        Assert.AreEqual(typeof(Nemesis_ClassFallback), classResolver.Resolve(
            Nemesis_MissingHintIdentity.Splash, typeof(Nemesis_HintedAnchor)));

        var fallback = new OnePageTypeResolver(() => [typeof(StartupSplash)]);
        Assert.AreEqual(typeof(StartupSplash), fallback.Resolve(
            Nemesis_MissingHintIdentity.Splash, typeof(IOnePageStartupSplash)),
            "Exhausted hints must fall through to ordinary interface-first selection.");
        var excludedHint = new OnePageTypeResolver(() => [typeof(Nemesis_ExcludedSplash), typeof(StartupSplash)]);
        Assert.AreEqual(typeof(StartupSplash), excludedHint.Resolve(
            Nemesis_ExcludedHintIdentity.Splash, typeof(IOnePageStartupSplash)),
            "A declaration hint must not turn an automatically excluded candidate into a default.");

        var hinted = new OnePageTypeResolver(() => duplicates);
        Type? finalSelection = typeof(HintLeft);
        void localOverrideHint(object? sender, PreviewTypeEventArgs e)
        {
            if (ReferenceEquals(sender, hinted))
            {
                Assert.AreEqual(typeof(HintRight), e.BestUI);
                e.BestUI = finalSelection;
            }
        }
        Framework.PreviewType += localOverrideHint;
        try
        {
            Assert.AreEqual(typeof(HintLeft), hinted.Resolve(Nemesis_OrderedHintIdentity.Splash,
                typeof(IOnePageStartupSplash)), "The application-wide hook retains final say over a hint.");
            finalSelection = null;
            Assert.IsNull(hinted.Resolve(Nemesis_OrderedHintIdentity.Splash, typeof(IOnePageStartupSplash)));
        }
        finally
        {
            Framework.PreviewType -= localOverrideHint;
        }
        Assert.AreEqual(typeof(HintRight), hinted.Resolve(Nemesis_OrderedHintIdentity.Splash,
            typeof(IOnePageStartupSplash)));
    }

    [TestMethod]
    public void CandidateInventoryRemainsCompleteWhileAutomaticSelectionHonorsExclusions()
    {
        var resolver = new OnePageTypeResolver(() =>
        [
            typeof(StartupSplash), typeof(StartupSplash), typeof(Nemesis_ExcludedSplash),
            typeof(Nemesis_AbstractSplash), typeof(Nemesis_OpenSplash<>), typeof(IOnePageStartupSplash), typeof(string),
        ]);
        int calls = 0;
        resolver.PreviewType += (_, e) =>
        {
            calls++;
            CollectionAssert.AreEquivalent(new[] { typeof(StartupSplash), typeof(Nemesis_ExcludedSplash) },
                e.Candidates.ToArray());
            Assert.AreEqual(typeof(StartupSplash), e.BestUI);
            Assert.IsTrue(((ICollection<Type>)e.Candidates).IsReadOnly);
            e.BestUI = typeof(Nemesis_ExcludedSplash);
        };

        Assert.AreEqual(typeof(Nemesis_ExcludedSplash), resolver.Resolve(
            Nemesis_ResolverIdentity.Splash, typeof(IOnePageStartupSplash)));
        Assert.AreEqual(1, calls);
    }

    [TestMethod]
    public void InstanceAndFrameworkPreviewShareTheFinalDecisionForZeroOneAndManyCandidates()
    {
        var events = new List<string>();
        OnePageTypeResolver? activeResolver = null;
        PreviewTypeEventArgs? activePreview = null;
        int globalCalls = 0;
        void localGlobal(object? sender, PreviewTypeEventArgs e)
        {
            if (e.ContractType != typeof(IOnePageStartupSplash)) return;
            Assert.AreSame(activeResolver, sender);
            Assert.AreSame(activePreview, e);
            Assert.IsTrue(e.Handled, "The application-wide preview must receive the same HandledEventArgs object.");
            Assert.AreEqual(typeof(string), e.BestUI);
            events.Add("global:" + e.Candidates.Count);
            globalCalls++;
            e.BestUI = typeof(Nemesis_RivalSplash);
        }
        void localFramework(object? sender, EventArgs e)
        {
            if (e is PreviewTypeEventArgs preview && preview.ContractType == typeof(IOnePageStartupSplash))
            {
                Assert.AreSame(activeResolver, sender);
                Assert.AreSame(activePreview, preview);
                Assert.AreEqual(typeof(Nemesis_RivalSplash), preview.BestUI);
                events.Add("framework:" + preview.Candidates.Count);
            }
        }

        Framework.PreviewType += localGlobal;
        Framework.FrameworkEventRaised += localFramework;
        try
        {
            Type[][] inventories = [[], [typeof(StartupSplash)], [typeof(StartupSplash), typeof(Nemesis_RivalSplash)]];
            foreach (var inventory in inventories)
            {
                activeResolver = new OnePageTypeResolver(() => inventory);
                void localInstance(object? sender, PreviewTypeEventArgs e)
                {
                    Assert.AreSame(activeResolver, sender);
                    Assert.AreEqual((Enum)Nemesis_ResolverIdentity.Splash, e.OnePageId);
                    Assert.AreEqual(typeof(IOnePageStartupSplash), e.ContractType);
                    CollectionAssert.AreEqual(inventory, e.Candidates.ToArray());
                    Assert.AreEqual(inventory.Length == 1 ? typeof(StartupSplash) : null, e.BestUI);
                    Assert.IsInstanceOfType<HandledEventArgs>(e);
                    activePreview = e;
                    events.Add("instance:" + e.Candidates.Count);
                    e.Handled = true;
                    // Only the final decision is validated; the global application hook can repair a local proposal.
                    e.BestUI = typeof(string);
                }
                activeResolver.PreviewType += localInstance;
                try
                {
                    Assert.AreEqual(typeof(Nemesis_RivalSplash), activeResolver.Resolve(
                        Nemesis_ResolverIdentity.Splash, typeof(IOnePageStartupSplash)));
                }
                finally
                {
                    activeResolver.PreviewType -= localInstance;
                }
            }
            CollectionAssert.AreEqual(new[]
            {
                "instance:0", "global:0", "framework:0",
                "instance:1", "global:1", "framework:1",
                "instance:2", "global:2", "framework:2",
            }, events);
        }
        finally
        {
            Framework.PreviewType -= localGlobal;
            Framework.FrameworkEventRaised -= localFramework;
        }
        Assert.AreEqual(3, globalCalls);
        Assert.AreEqual(typeof(StartupSplash), new OnePageTypeResolver(() => [typeof(StartupSplash)]).Resolve(
            Nemesis_ResolverIdentity.Splash, typeof(IOnePageStartupSplash)));
        Assert.AreEqual(3, globalCalls, "No static handler may survive this verification's lifetime.");
    }

    [TestMethod]
    public void GlobalVetoesAndInvalidFinalSelectionsDoNotBecomeCachedResults()
    {
        var resolver = new OnePageTypeResolver(() => [typeof(StartupSplash)]);
        void localVeto(object? sender, PreviewTypeEventArgs e)
        {
            if (ReferenceEquals(sender, resolver)) e.BestUI = null;
        }
        Framework.PreviewType += localVeto;
        try
        {
            Assert.IsNull(resolver.Resolve(Nemesis_ResolverIdentity.Splash, typeof(IOnePageStartupSplash)));
        }
        finally
        {
            Framework.PreviewType -= localVeto;
        }
        Assert.AreEqual(typeof(StartupSplash), resolver.Resolve(
            Nemesis_ResolverIdentity.Splash, typeof(IOnePageStartupSplash)));

        foreach (var invalid in new[]
        {
            typeof(string), typeof(IOnePageStartupSplash), typeof(Nemesis_AbstractSplash), typeof(Nemesis_OpenSplash<>),
        })
        {
            void localInvalid(object? sender, PreviewTypeEventArgs e)
            {
                if (ReferenceEquals(sender, resolver)) e.BestUI = invalid;
            }
            Framework.PreviewType += localInvalid;
            try
            {
                Assert.ThrowsExactly<InvalidOperationException>(() => resolver.Resolve(
                    Nemesis_ResolverIdentity.Splash, typeof(IOnePageStartupSplash)));
            }
            finally
            {
                Framework.PreviewType -= localInvalid;
            }
            Assert.AreEqual(typeof(StartupSplash), resolver.Resolve(
                Nemesis_ResolverIdentity.Splash, typeof(IOnePageStartupSplash)));
        }

        void localInvalidLast(object? sender, EventArgs e)
        {
            if (ReferenceEquals(sender, resolver) && e is PreviewTypeEventArgs preview) preview.BestUI = typeof(string);
        }
        Framework.FrameworkEventRaised += localInvalidLast;
        try
        {
            Assert.ThrowsExactly<InvalidOperationException>(() => resolver.Resolve(
                Nemesis_ResolverIdentity.Splash, typeof(IOnePageStartupSplash)),
                "Validation belongs after the final FrameworkEventRaised observer has returned.");
        }
        finally
        {
            Framework.FrameworkEventRaised -= localInvalidLast;
        }
        Assert.AreEqual(typeof(StartupSplash), resolver.Resolve(
            Nemesis_ResolverIdentity.Splash, typeof(IOnePageStartupSplash)));
    }
}
