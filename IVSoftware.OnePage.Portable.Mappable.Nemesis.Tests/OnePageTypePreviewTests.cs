using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable.Events;
using static IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests.Nemesis_InstanceDiscoveryFixtures;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Verifies identity-first discovery and arbitration without constructing candidate peers.
/// </summary>
[TestClass]
[DoNotParallelize]
public class OnePageTypePreviewTests
{
    public enum DeclaredId
    {
        [OnePageType<ILeaf>, OnePageDefault] Interface,
        [OnePageType<Nemesis_LeafPlatform>] Concrete,
        [OnePageType<IAmbiguous>] Ambiguous,
        Ordinary,
        [OnePageType<ILeaf>, OnePage<ILeaf>] DuplicateType,
    }

    public enum NoDefault { Ordinary }
    public enum DuplicateDefaults
    {
        [OnePageDefault] First,
        [OnePageDefault] Second,
    }

    [OnePageType<ILeaf>]
    public interface DeclaredType { }

    [TestMethod]
    public void RenamedAttributeExposesItsTypeOnBothTypesAndEnumMembers()
    {
        Assert.AreSame(typeof(ILeaf), new OnePageTypeAttribute<ILeaf>().Type);
        Assert.AreSame(typeof(ILeaf), typeof(DeclaredType).GetOnePageTypeFromAttribute());
        Assert.AreSame(typeof(ILeaf), DeclaredId.Interface.GetOnePageTypeFromAttribute());
        Assert.IsNull(typeof(OnePageTypeAttribute).Assembly.GetType(
            "IVSoftware.OnePage.Portable.Interface.Views.Attributes.OnePageTemplateAttribute"));
    }

    [TestMethod]
    public void EnumIdentityResolvesTheLeafPairWithoutCreatingEitherCandidate()
    {
        int before = Nemesis_Metadata.Constructions;
        var resolved = new PreviewTypeEventArgs(DeclaredId.Interface);
        Assert.AreEqual((Enum)DeclaredId.Interface, resolved.OnePageId);
        Assert.AreSame(typeof(ILeaf), resolved.BestDerivedOnePageInterface);
        CollectionAssert.AreEqual(new[] { typeof(ILeaf) }, resolved.DerivedOnePageInterfaces);
        CollectionAssert.AreEqual(new[] { typeof(Nemesis_LeafPortable) }, resolved.PortableContexts);
        CollectionAssert.AreEqual(new[] { typeof(Nemesis_LeafPlatform) }, resolved.PlatformContexts);
        Assert.AreSame(typeof(Nemesis_LeafPortable), resolved.BestPortableContext);
        Assert.AreSame(typeof(Nemesis_LeafPlatform), resolved.BestPlatformContext);
        Assert.AreEqual(before, Nemesis_Metadata.Constructions);
    }

    [TestMethod]
    public void InstanceRequestsUseTheRenamedDeclarationThroughTheSharedDiscoveryPath()
    {
        var request = new Nemesis_AmbiguousRequest { OnePageId = DeclaredId.Interface };
        int before = Nemesis_Metadata.Constructions;
        var resolved = new PreviewTypeEventArgs(request);
        Assert.AreSame(typeof(ILeaf), resolved.BestDerivedOnePageInterface);
        Assert.AreSame(typeof(Nemesis_LeafPortable), resolved.BestPortableContext);
        Assert.AreSame(typeof(Nemesis_LeafPlatform), resolved.BestPlatformContext);
        Assert.AreEqual(before, Nemesis_Metadata.Constructions);
    }

    [TestMethod]
    public void OriginalDeclarationsStillResolveThroughTheEnumEntryPoint()
    {
        var resolved = new PreviewTypeEventArgs(Identity.DeclaredInterface);
        Assert.AreSame(typeof(ILeaf), resolved.BestDerivedOnePageInterface);
        Assert.AreSame(typeof(Nemesis_LeafPortable), resolved.BestPortableContext);
        Assert.AreSame(typeof(Nemesis_LeafPlatform), resolved.BestPlatformContext);
    }

    [TestMethod]
    public void ConcreteDeclarationStaysAuthoritativeWithoutInventingACounterpart()
    {
        int before = Nemesis_Metadata.Constructions;
        var resolved = new PreviewTypeEventArgs(DeclaredId.Concrete);
        CollectionAssert.AreEqual(new[] { typeof(Nemesis_LeafPlatform) }, resolved.PlatformContexts);
        Assert.IsEmpty(resolved.PortableContexts);
        Assert.AreSame(typeof(Nemesis_LeafPlatform), resolved.BestPlatformContext);
        Assert.IsNull(resolved.BestPortableContext);
        Assert.AreEqual(before, Nemesis_Metadata.Constructions);
    }

    [TestMethod]
    public void AmbiguousDeclarationsRemainUnresolvedForArbitration()
    {
        var resolved = new PreviewTypeEventArgs(DeclaredId.Ambiguous);
        CollectionAssert.AreEquivalent(new[] { typeof(Nemesis_AmbiguousPortableA), typeof(Nemesis_AmbiguousPortableB) }, resolved.PortableContexts);
        CollectionAssert.AreEquivalent(new[] { typeof(Nemesis_AmbiguousPlatformA), typeof(Nemesis_AmbiguousPlatformB) }, resolved.PlatformContexts);
        Assert.IsNull(resolved.BestPortableContext);
        Assert.IsNull(resolved.BestPlatformContext);
    }

    [TestMethod]
    public void AnUndeclaredIdentityCanBeResolvedByTheExistingPreviewHook()
    {
        var resolved = new PreviewTypeEventArgs(DeclaredId.Ordinary);
        var envelope = new FrameworkEventSender(this, StdFrameworkEventId.PreviewType);
        var trace = new List<string>();
        int before = Nemesis_Metadata.Constructions;
        Assert.IsEmpty(resolved.PortableContexts);
        Assert.IsEmpty(resolved.PlatformContexts);
        Framework.PreviewType += Preview;
        Framework.FrameworkEventRaised += Broadcast;
        try
        {
            Assert.AreSame(resolved, PreviewTypeEventArgs.Raise(envelope, resolved));
            CollectionAssert.AreEqual(new[] { "preview", "broadcast" }, trace);
            Assert.AreSame(typeof(Nemesis_LeafPlatform), resolved.BestPlatformContext);
            Assert.AreEqual(before, Nemesis_Metadata.Constructions);
        }
        finally
        {
            Framework.PreviewType -= Preview;
            Framework.FrameworkEventRaised -= Broadcast;
        }

        void Preview(object? sender, PreviewTypeEventArgs e)
        {
            Assert.AreSame(envelope, sender);
            Assert.AreSame(resolved, e);
            Assert.AreEqual((Enum)DeclaredId.Ordinary, e.OnePageId);
            e.BestPlatformContext = typeof(Nemesis_LeafPlatform);
            e.Handled = true;
            trace.Add("preview");
        }

        void Broadcast(object? sender, EventArgs e)
        {
            Assert.AreSame(envelope, sender);
            Assert.AreSame(resolved, e);
            Assert.IsTrue(resolved.Handled);
            trace.Add("broadcast");
        }
    }

    [TestMethod]
    public void ConflictingTypeDeclarationsUseTheFailurePolicy()
        => Assert.ThrowsExactly<InvalidOperationException>(() => new PreviewTypeEventArgs(DeclaredId.DuplicateType));

    [TestMethod]
    public void NullEnumIdentityUsesTheFailurePolicy()
        => Assert.ThrowsExactly<ArgumentException>(() => new PreviewTypeEventArgs((Enum)null!));

    [TestMethod]
    public void PublishedDefaultLookupPreservesZeroAndReturnsNullForAbsence()
    {
        Assert.AreEqual((Enum)DeclaredId.Interface, typeof(DeclaredId).GetOnePageDefault());
        Assert.IsNull(typeof(NoDefault).GetOnePageDefault());
        Assert.ThrowsExactly<InvalidOperationException>(() => typeof(DuplicateDefaults).GetOnePageDefault());
        Assert.ThrowsExactly<ArgumentException>(() => typeof(string).GetOnePageDefault());
    }
}
