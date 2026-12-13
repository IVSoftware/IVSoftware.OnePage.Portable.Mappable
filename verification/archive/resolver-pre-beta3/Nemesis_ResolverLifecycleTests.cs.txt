using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Common;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.Events;
using static IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests.Nemesis_ResolverLifecycleFixtures;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Verifies preview arbitration, identity, cache lifetime and lateral rejection in the copied resolver.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - Shared-cache behavior is characterized explicitly; identity and generic-preview promises are regression checks.
/// - No private cache resets or production diagnostic changes are used to obtain passing results.
/// </remarks>
[TestClass]
public sealed class Nemesis_ResolverLifecycleTests
{
    [TestMethod]
    public void PreviewRunsBeforeBroadcastAndPreservesTheRequestWithoutConstruction()
    {
        var trace = new List<string>();
        var constructionCount = ConstructionCount;
        var request = new PreviewTypeEventArgs(Identity.Preview, typeof(INemesisLifecycleView));
        var originalPlatform = request.BestUI;

        Framework.PreviewType += Preview;
        Framework.FrameworkEventRaised += Broadcast;
        try
        {
            var returned = PreviewTypeEventArgs.Raise(request);
            string actual = string.Join("\n", trace);
            string expected = "preview:Preview:INemesisLifecycleView:NemesisLifecycleView:NemesisLifecycleViewImpl\n"
                + "broadcast:Preview:NemesisLifecycleAlternative:handled=True";

            Assert.AreEqual(expected, actual);
            Assert.AreSame(request, returned);
            Assert.AreEqual(typeof(NemesisLifecycleAlternative), returned.BestUI);
            Assert.AreEqual(constructionCount, ConstructionCount, "Resolution must not construct either lateral.");
        }
        finally
        {
            Framework.PreviewType -= Preview;
            Framework.FrameworkEventRaised -= Broadcast;
            request.BestUI = originalPlatform;
        }

        void Preview(object? sender, PreviewTypeEventArgs e)
        {
            Assert.AreEqual(nameof(Framework), sender);
            Assert.AreSame(request, e);
            trace.Add($"preview:{e.OnePageId}:{e.OnePageDerivedType?.Name}:{e.BestUI?.Name}:{e.BestImpl?.Name}");
            e.BestUI = typeof(NemesisLifecycleAlternative);
            e.Handled = true;
        }

        void Broadcast(object? sender, EventArgs e)
        {
            Assert.AreEqual(nameof(Framework), sender);
            Assert.AreSame(request, e);
            trace.Add($"broadcast:{request.OnePageId}:{request.BestUI?.Name}:handled={request.Handled}");
        }
    }

    [TestMethod]
    [TestCategory("Characterization")]
    public void NamedIdentityCacheSharesPreviewChangesAndKeepsOtherIdentitiesIndependent()
    {
        var first = new PreviewTypeEventArgs(Identity.Cache, typeof(INemesisLifecycleView));
        var originalPlatform = first.BestUI;
        try
        {
            first.BestUI = typeof(NemesisLifecycleAlternative);
            var second = new PreviewTypeEventArgs(Identity.Cache, typeof(INemesisLifecycleView));
            var other = new PreviewTypeEventArgs(Identity.CacheOther, typeof(INemesisLifecycleView));

            Assert.AreNotSame(first, second);
            Assert.AreEqual(typeof(NemesisLifecycleAlternative), second.BestUI);
            Assert.AreEqual(typeof(NemesisLifecycleView), other.BestUI);

            Framework.PreviewType += Veto;
            try
            {
                PreviewTypeEventArgs.Raise(second);
            }
            finally
            {
                Framework.PreviewType -= Veto;
            }

            string actual = $"first:{first.BestUI?.Name ?? "null"}\n"
                + $"second:{second.BestUI?.Name ?? "null"}\n"
                + $"other:{other.OnePageId}:{other.BestUI?.Name}";
            string expected = "first:null\nsecond:null\nother:CacheOther:NemesisLifecycleView";
            Assert.AreEqual(expected, actual, "Wrappers currently share their cached TypeResolve, including preview vetoes.");
        }
        finally
        {
            first.BestUI = originalPlatform;
        }

        static void Veto(object? sender, PreviewTypeEventArgs e) => e.BestUI = null;
    }

    [TestMethod]
    [TestCategory("Regression")]
    public void EachAutoIdentityMustReachPreviewWithItsOwnRequestedOpid()
    {
        var firstId = (AutoIdentity)0x10000101;
        var secondId = (AutoIdentity)0x10000102;
        var observed = new List<Enum?>();

        Framework.PreviewType += Observe;
        try
        {
            var first = PreviewTypeEventArgs.Raise(new PreviewTypeEventArgs(firstId, typeof(INemesisLifecycleView)));
            var second = PreviewTypeEventArgs.Raise(new PreviewTypeEventArgs(secondId, typeof(INemesisLifecycleView)));

            Assert.AreEqual(firstId, first.OnePageId);
            Assert.AreEqual(typeof(NemesisLifecycleView), second.BestUI);
            Assert.AreEqual(typeof(NemesisLifecycleViewImpl), second.BestImpl);
            Assert.AreEqual(secondId, second.OnePageId,
                "A shared type proposal must not replace the second request's OnePage identity with the first request's identity.");
            CollectionAssert.AreEqual(new Enum[] { firstId, secondId }, observed.ToArray());
        }
        finally
        {
            Framework.PreviewType -= Observe;
        }

        void Observe(object? sender, PreviewTypeEventArgs e) => observed.Add(e.OnePageId);
    }

    [TestMethod]
    [TestCategory("Compatibility")]
    public void GenericSelfRaiseMustReachStaticPreviewBeforeGeneralBroadcast()
    {
        var trace = new List<string>();
        var request = new PreviewTypeEventArgs<INemesisLifecycleView>(Identity.Generic);
        Framework.PreviewType += Preview;
        Framework.FrameworkEventRaised += Broadcast;
        try
        {
            var returned = PreviewTypeEventArgs.Raise(request);
            Assert.AreSame(request, returned);
            string actual = string.Join("\n", trace);
            string expected = "preview\nbroadcast";
            Assert.AreEqual(expected, actual,
                "The public self-raising generic wrapper should expose the same application arbitration point.");
        }
        finally
        {
            Framework.PreviewType -= Preview;
            Framework.FrameworkEventRaised -= Broadcast;
        }

        void Preview(object? sender, PreviewTypeEventArgs e)
        {
            Assert.AreEqual(nameof(Framework), sender);
            Assert.AreSame(request, e);
            trace.Add("preview");
        }

        void Broadcast(object? sender, EventArgs e)
        {
            Assert.AreEqual(nameof(Framework), sender);
            Assert.AreSame(request, e);
            trace.Add("broadcast");
        }
    }

    [TestMethod]
    public void ClosedGenericTypesRegisterOnceAndKeepExplicitSenderAndDispatchOrder()
    {
        var sender = new object();
        var trace = new List<string>();
        var requests = new PreviewTypeEventArgs[]
        {
            new PreviewTypeEventArgs<INemesisLifecycleView>(Identity.Generic),
            new PreviewTypeEventArgs<INemesisLifecycleView>(Identity.Generic),
            new PreviewTypeEventArgs<INemesisDerivedView>(Identity.Derived),
        };
        PreviewTypeEventArgs? current = null;
        Framework.PreviewType += Preview;
        Framework.FrameworkEventRaised += Broadcast;
        try
        {
            foreach (var request in requests)
            {
                current = request;
                Assert.AreSame(request, Framework.RaiseEvent(sender, request));
            }

            string actual = string.Join("\n", trace);
            string expected = "preview:Generic\nbroadcast:Generic\n"
                + "preview:Generic\nbroadcast:Generic\n"
                + "preview:Derived\nbroadcast:Derived";
            Assert.AreEqual(expected, actual,
                "Each closed type must reach preview exactly once, including repeated instances of the same type.");
        }
        finally
        {
            Framework.PreviewType -= Preview;
            Framework.FrameworkEventRaised -= Broadcast;
        }

        void Preview(object? actualSender, PreviewTypeEventArgs e)
        {
            Assert.AreSame(sender, actualSender);
            Assert.AreSame(current, e);
            e.Handled = true;
            trace.Add($"preview:{e.OnePageId}");
        }

        void Broadcast(object? actualSender, EventArgs e)
        {
            Assert.AreSame(sender, actualSender);
            Assert.AreSame(current, e);
            Assert.IsTrue(current!.Handled, "General observers must see the dedicated preview's completed changes.");
            trace.Add($"broadcast:{current.OnePageId}");
        }
    }

    [TestMethod]
    public void RoleAndUnaryRejectionsPreserveProposalsAndPermitACoherentUnaryPair()
    {
        var request = new PreviewTypeEventArgs(Identity.Roles, typeof(NemesisLifecycleViewImpl));
        var platform = request.BestUI;
        var portable = request.BestImpl;
        try
        {
            Assert.ThrowsExactly<InvalidCastException>(() => request.BestUI = typeof(NemesisLifecycleViewImpl));
            Assert.ThrowsExactly<InvalidCastException>(() => request.BestImpl = typeof(NemesisLifecycleView));
            Assert.ThrowsExactly<EUDContractException>(() => request.BestUI = typeof(NemesisLifecycleUnary));
            Assert.ThrowsExactly<EUDContractException>(() => request.BestImpl = typeof(NemesisLifecycleUnary));
            Assert.AreEqual(platform, request.BestUI);
            Assert.AreEqual(portable, request.BestImpl);

            request.BestImpl = null;
            request.BestUI = typeof(NemesisLifecycleUnary);
            request.BestImpl = typeof(NemesisLifecycleUnary);
            Assert.IsTrue(new TypeResolve { BestUI = request.BestUI, BestImpl = request.BestImpl }.IsValid);
            string actual = $"platform:{request.BestUI?.Name}\nportable:{request.BestImpl?.Name}";
            string expected = "platform:NemesisLifecycleUnary\nportable:NemesisLifecycleUnary";
            Assert.AreEqual(expected, actual);
        }
        finally
        {
            request.BestUI = null;
            request.BestImpl = null;
            request.BestUI = platform;
            request.BestImpl = portable;
        }
    }

    [TestMethod]
    public void InvalidInputsRejectBeforeAnyPreviewOrBroadcast()
    {
        int previews = 0, broadcasts = 0;
        Framework.PreviewType += Preview;
        Framework.FrameworkEventRaised += Broadcast;
        try
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => new PreviewTypeEventArgs(null!, typeof(INemesisLifecycleView)));
            Assert.ThrowsExactly<InvalidOperationException>(() => new PreviewTypeEventArgs(OnePageReserved.DefaultId, typeof(INemesisLifecycleView)));
            Assert.ThrowsExactly<InvalidOperationException>(() => new PreviewTypeEventArgs(OnePageReserved.Uninitialized, typeof(INemesisLifecycleView)));
            Assert.ThrowsExactly<NullReferenceException>(() => new PreviewTypeEventArgs(Identity.MissingType, null));
            Assert.AreEqual(0, previews);
            Assert.AreEqual(0, broadcasts);
        }
        finally
        {
            Framework.PreviewType -= Preview;
            Framework.FrameworkEventRaised -= Broadcast;
        }

        void Preview(object? sender, PreviewTypeEventArgs e) => previews++;
        void Broadcast(object? sender, EventArgs e) => broadcasts++;
    }

    [TestMethod]
    public void DerivedInterfaceDiscoveryHonorsExplicitOptOut()
    {
        var request = new PreviewTypeEventArgs(Identity.Derived, typeof(NemesisDerivedViewImpl));
        Assert.AreEqual(typeof(INemesisDerivedView), request.OnePageDerivedType);
        Assert.AreEqual(typeof(NemesisDerivedView), request.BestUI);
        Assert.AreEqual(typeof(NemesisDerivedViewImpl), request.BestImpl);
    }
}
