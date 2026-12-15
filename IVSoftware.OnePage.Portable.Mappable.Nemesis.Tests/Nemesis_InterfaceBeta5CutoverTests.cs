using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable.Events;
using static IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests.Nemesis_InstanceDiscoveryFixtures;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Nemesis-generated verification that beta.5 metadata does not enable deferred resolution paths.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; extends peer verification without changing existing expectations.
/// - Runtime names and plural requirements remain declarations for a later resolution ticket.
/// </remarks>
[TestClass, DoNotParallelize]
public sealed class Nemesis_InterfaceBeta5CutoverTests
{
    /// <summary>
    /// Combines bootstrap readiness, default selection, and a generic type declaration.
    /// </summary>
    public enum BootstrapDefaultId
    {
        [OnePageBootstrap, OnePageDefault, OnePageType<ILeaf>]
        Admin,
    }

    /// <summary>
    /// Declares known-looking names and plural candidates that must remain unresolved.
    /// </summary>
    public enum DeferredId
    {
        [OnePageType(nameof(Nemesis_LeafPlatform))]
        Named,
        [OnePageTypes(typeof(ILeaf))]
        Plural,
        [OnePageTypes(typeof(ILeaf))]
        [OnePageTypes(nameof(Nemesis_LeafPlatform))]
        MixedPlural,
    }

    /// <summary>
    /// Checks that name-only and plural metadata remain available for later PreviewType arbitration.
    /// </summary>
    [TestMethod]
    public void DeferredDeclarationsPreserveIdentityWithoutChoosingOrConstructingPeers()
    {
        int before = Nemesis_Metadata.Constructions;
        foreach (Enum opid in Enum.GetValues(typeof(DeferredId)))
        {
            Assert.IsNull(opid.GetOnePageTypeFromAttribute(), opid.ToString());
            var request = new PreviewTypeEventArgs(opid);
            Assert.AreEqual(opid, request.OnePageId);
            Assert.IsFalse(request.Handled);
            Assert.AreSame(typeof(IOnePageMappable), request.BestDerivedOnePageInterface);
            Assert.IsEmpty(request.DerivedOnePageInterfaces);
            Assert.IsEmpty(request.PlatformContexts);
            Assert.IsEmpty(request.PortableContexts);
            Assert.IsNull(request.BestPlatformContext);
            Assert.IsNull(request.BestPortableContext);
        }
        Assert.AreEqual(before, Nemesis_Metadata.Constructions);
    }

    /// <summary>
    /// Checks the relocated public attribute identity and absence of compiled ordered-candidate metadata.
    /// </summary>
    [TestMethod]
    public void PublishedAttributeNamespaceAndDeferredOrderedCandidateSurfaceMatchTheCutover()
    {
        Assert.AreEqual("IVSoftware.OnePage.Portable.Interface.Mappable.Attributes.OnePageTypeAttribute", typeof(OnePageTypeAttribute).FullName);
        Assert.IsNull(typeof(PreviewTypeEventArgs).GetProperty("HasOrderedCandidates"));
        Assert.AreEqual(nameof(Nemesis_LeafPlatform), new OnePageTypeAttribute(nameof(Nemesis_LeafPlatform)).Name);
        Assert.IsNull(new OnePageTypeAttribute(nameof(Nemesis_LeafPlatform)).Type);
    }

    /// <summary>
    /// Checks the combined bootstrap/default/generic annotation against published Interface beta.5.
    /// </summary>
    [TestMethod]
    public void BootstrapDefaultAndGenericTypeCoexistAndResolveWithoutConstructingPeers()
    {
        var member = typeof(BootstrapDefaultId).GetField(nameof(BootstrapDefaultId.Admin))!;
        Assert.IsTrue(member.IsDefined(typeof(OnePageBootstrapAttribute), false));
        Assert.IsTrue(member.IsDefined(typeof(OnePageDefaultAttribute), false));
        Assert.AreEqual((Enum)BootstrapDefaultId.Admin, typeof(BootstrapDefaultId).GetOnePageDefault());
        Assert.AreSame(typeof(ILeaf), BootstrapDefaultId.Admin.GetOnePageTypeFromAttribute());
        int before = Nemesis_Metadata.Constructions;
        var request = new PreviewTypeEventArgs(BootstrapDefaultId.Admin);
        Assert.AreSame(typeof(ILeaf), request.BestDerivedOnePageInterface);
        Assert.AreSame(typeof(Nemesis_LeafPortable), request.BestPortableContext);
        Assert.AreSame(typeof(Nemesis_LeafPlatform), request.BestPlatformContext);
        Assert.AreEqual(before, Nemesis_Metadata.Constructions);
    }
}
