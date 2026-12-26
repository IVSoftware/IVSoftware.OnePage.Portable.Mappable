using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Events;
using static IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests.Nemesis_InstanceDiscoveryFixtures;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Verifies current instance discovery without reviving the retired cached resolver API.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; replaces the archived pre-beta.3 resolver scenarios.
/// - Candidate membership, ambiguity and event identity are separate assertions.
/// - Metadata resolution must not construct either proposed peer.
/// </remarks>
[TestClass]
public sealed class Nemesis_InstanceDiscoveryTests
{
    [TestMethod]
    public void RuntimeInterfaceDepthRetainsBothLevelsAndSelectsTheLeafPair()
    {
        var request = new Nemesis_LeafRequest();
        int before = Nemesis_Metadata.Constructions;
        var resolved = new PreviewTypeEventArgs(request);
        CollectionAssert.AreEqual(new[] { typeof(ILeaf), typeof(IBase) }, resolved.DerivedOnePageInterfaces);
        Assert.AreSame(typeof(ILeaf), resolved.BestDerivedOnePageInterface);
        AssertLeafPair(resolved);
        Assert.AreEqual(before, Nemesis_Metadata.Constructions);
    }

    [TestMethod]
    public void UnrelatedDepthZeroBranchesRetainAllCandidatesWithoutInventingOneInterface()
    {
        var resolved = new PreviewTypeEventArgs(new Nemesis_BranchRequest());
        CollectionAssert.AreEquivalent(new[] { typeof(ILeft), typeof(IRight) }, resolved.DerivedOnePageInterfaces);
        Assert.AreSame(typeof(IOnePageMappable), resolved.BestDerivedOnePageInterface);
        CollectionAssert.AreEqual(new[] { typeof(Nemesis_LeftPortable) }, resolved.PortableContexts);
        CollectionAssert.AreEqual(new[] { typeof(Nemesis_RightPlatform) }, resolved.PlatformContexts);
        Assert.AreSame(typeof(Nemesis_LeftPortable), resolved.BestPortableContext);
        Assert.AreSame(typeof(Nemesis_RightPlatform), resolved.BestPlatformContext);
    }

    [TestMethod]
    public void AmbiguityRetainsConcreteClosedCandidatesAndLeavesBothChoicesUnresolved()
    {
        var resolved = new PreviewTypeEventArgs(new Nemesis_AmbiguousRequest());
        AssertAmbiguous(resolved);
        Assert.AreSame(typeof(IAmbiguous), resolved.BestDerivedOnePageInterface);
    }

    [TestMethod]
    public void AuthoritativeConcreteDeclarationDoesNotDiscoverItsUndeclaredCounterpart()
    {
        var request = new Nemesis_AmbiguousRequest { OnePageId = Identity.DeclaredClass };
        var resolved = new PreviewTypeEventArgs(request);
        CollectionAssert.AreEqual(new[] { typeof(ILeaf) }, resolved.DerivedOnePageInterfaces);
        CollectionAssert.AreEqual(new[] { typeof(Nemesis_LeafPlatform) }, resolved.PlatformContexts);
        Assert.IsEmpty(resolved.PortableContexts);
        Assert.AreSame(typeof(Nemesis_LeafPlatform), resolved.BestPlatformContext);
        Assert.IsNull(resolved.BestPortableContext);
    }

    [TestMethod]
    public void AuthoritativeInterfaceDeclarationUsesItsOwnCandidatesInsteadOfRuntimeInterfaces()
    {
        var request = new Nemesis_AmbiguousRequest { OnePageId = Identity.DeclaredInterface };
        int before = Nemesis_Metadata.Constructions;
        var resolved = new PreviewTypeEventArgs(request);
        CollectionAssert.AreEqual(new[] { typeof(ILeaf) }, resolved.DerivedOnePageInterfaces);
        AssertLeafPair(resolved);
        Assert.AreEqual(before, Nemesis_Metadata.Constructions);
    }

    [TestMethod]
    public void AuthoritativeInterfaceStillRequiresAnUnambiguousChoiceForEachRole()
    {
        var resolved = new PreviewTypeEventArgs(new Nemesis_LeafRequest { OnePageId = Identity.DeclaredAmbiguous });
        AssertAmbiguous(resolved);
        CollectionAssert.AreEqual(new[] { typeof(IAmbiguous) }, resolved.DerivedOnePageInterfaces);
    }

    [TestMethod]
    [DataRow(Identity.AbstractDeclaration)]
    public void NonRealizableDeclarationsFallBackToTheActualInstanceContract(Identity identity)
    {
        var resolved = new PreviewTypeEventArgs(new Nemesis_LeafRequest { OnePageId = identity });
        AssertLeafPair(resolved);
        Assert.AreSame(typeof(ILeaf), resolved.BestDerivedOnePageInterface);
    }

    [TestMethod]
    public void AContractWithoutCandidatesRemainsAvailableForPreviewArbitration()
    {
        var request = new Nemesis_AbsentRequest();
        var resolved = new PreviewTypeEventArgs(request);
        Assert.AreSame(typeof(IAbsent), resolved.BestDerivedOnePageInterface);
        Assert.IsEmpty(resolved.PlatformContexts);
        Assert.IsEmpty(resolved.PortableContexts);
        Assert.IsNull(resolved.BestPlatformContext);
        Assert.IsNull(resolved.BestPortableContext);
    }

    [TestMethod]
    public void PreviewOverridesReachBroadcastWithTheSameEnvelopeAndArguments()
    {
        var request = new Nemesis_AmbiguousRequest();
        var resolved = new PreviewTypeEventArgs(request);
        var sender = new FrameworkEventSender(request, StdFrameworkEventId.PreviewType);
        var trace = new List<string>();
        Framework.PreviewType += Preview;
        Framework.FrameworkEventRaised += Broadcast;
        try
        {
            Assert.AreSame(resolved, PreviewTypeEventArgs.Raise(sender, resolved));
            CollectionAssert.AreEqual(new[] { "preview", "broadcast" }, trace);
            Assert.AreSame(typeof(Nemesis_AmbiguousPlatformB), resolved.BestPlatformContext);
            Assert.AreSame(typeof(Nemesis_AmbiguousPortableA), resolved.BestPortableContext);
            Assert.IsTrue(resolved.Handled);
        }
        finally
        {
            Framework.PreviewType -= Preview;
            Framework.FrameworkEventRaised -= Broadcast;
        }

        void Preview(object? actualSender, PreviewTypeEventArgs e)
        {
            Assert.AreSame(sender, actualSender);
            Assert.AreSame(resolved, e);
            trace.Add("preview");
            e.BestPlatformContext = typeof(Nemesis_AmbiguousPlatformB);
            e.BestPortableContext = typeof(Nemesis_AmbiguousPortableA);
            e.Handled = true;
        }

        void Broadcast(object? actualSender, EventArgs e)
        {
            Assert.AreSame(sender, actualSender);
            Assert.AreSame(resolved, e);
            Assert.IsTrue(resolved.Handled);
            Assert.AreSame(typeof(Nemesis_AmbiguousPlatformB), resolved.BestPlatformContext);
            trace.Add("broadcast");
        }
    }

    [TestMethod]
    public void IndependentRequestsDoNotSharePreviewOverridesOrCandidateArrays()
    {
        var first = new PreviewTypeEventArgs(new Nemesis_LeafRequest());
        first.BestPlatformContext = null;
        first.PlatformContexts[0] = typeof(Nemesis_RightPlatform);
        var secondRequest = new Nemesis_LeafRequest { OnePageId = Identity.Other };
        var second = new PreviewTypeEventArgs(secondRequest);
        AssertLeafPair(second);
        Assert.AreEqual((Enum)Identity.Other, second.OnePageId);
        Assert.AreNotSame(first.PlatformContexts, second.PlatformContexts);
        Assert.IsNull(first.BestPlatformContext);
    }

    private static void AssertLeafPair(PreviewTypeEventArgs resolved)
    {
        CollectionAssert.AreEqual(new[] { typeof(Nemesis_LeafPortable) }, resolved.PortableContexts);
        CollectionAssert.AreEqual(new[] { typeof(Nemesis_LeafPlatform) }, resolved.PlatformContexts);
        Assert.AreSame(typeof(Nemesis_LeafPortable), resolved.BestPortableContext);
        Assert.AreSame(typeof(Nemesis_LeafPlatform), resolved.BestPlatformContext);
    }

    private static void AssertAmbiguous(PreviewTypeEventArgs resolved)
    {
        CollectionAssert.AreEquivalent(new[] { typeof(Nemesis_AmbiguousPortableA), typeof(Nemesis_AmbiguousPortableB) }, resolved.PortableContexts);
        CollectionAssert.AreEquivalent(new[] { typeof(Nemesis_AmbiguousPlatformA), typeof(Nemesis_AmbiguousPlatformB) }, resolved.PlatformContexts);
        Assert.IsNull(resolved.BestPortableContext);
        Assert.IsNull(resolved.BestPlatformContext);
    }
}
