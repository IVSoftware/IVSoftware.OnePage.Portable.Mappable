using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SharedCommon = IVSoftware.Portable.Common.Common;

[assembly: DoNotParallelize]

namespace OnePage.DerivedInterface.Checks;

public interface IPublicBase : IOnePageMappable { }
public interface IPublicLeaf : IPublicBase { }
internal interface IInternalLeaf : IPublicBase { }
public sealed class PublicInternalLeafImpl : OPMappableImpl, IInternalLeaf { }

/// <summary>
/// Distinguishes local contract introspection from exported implementation discovery.
/// </summary>
[TestClass]
public sealed class DerivedInterfaceTests
{
    [TestMethod]
    public void KnownClassFindsItsMostDerivedPublicInterface()
    {
        Assert.AreEqual(typeof(IPublicLeaf), typeof(PublicLeafImpl).GetDerivedIMappable());
    }

    [TestMethod]
    public void KnownClassFindsItsInternalSpecialization()
    {
        Assert.IsFalse(typeof(IInternalLeaf).IsVisible);
        Assert.AreEqual(typeof(IInternalLeaf), typeof(InternalLeafImpl).GetDerivedIMappable());
    }

    [TestMethod]
    public void KnownInternalInterfaceDoesNotNeedGlobalCacheMembership()
    {
        Assert.IsFalse(SharedCommon.TypeCache.Values.Contains(typeof(IInternalLeaf)));
        Assert.AreEqual(typeof(IInternalLeaf), typeof(IInternalLeaf).GetDerivedIMappable());
    }

    [TestMethod]
    public void LazyPropertySeesTheInternalContractDuringBaseConstruction()
    {
        var instance = new InternalLeafImpl();
        Assert.AreEqual(typeof(IInternalLeaf), instance.ContractDuringBaseConstruction);
        Assert.AreEqual(typeof(IInternalLeaf), instance.DerivedOnePageInterface);
        Assert.AreSame(instance.DerivedOnePageInterface, instance.DerivedOnePageInterface);
    }

    [TestMethod]
    public void ExportedImplementationMatchesAnInternalContractWithoutCachingThatInterface()
    {
        Assert.IsFalse(SharedCommon.TypeCache.Values.Contains(typeof(IInternalLeaf)));
        var matches = SharedCommon.TypeCache.Values
            .Where(type => type.IsClass && !type.IsAbstract && !type.ContainsGenericParameters &&
                typeof(IInternalLeaf).IsAssignableFrom(type))
            .ToArray();
        CollectionAssert.Contains(matches, typeof(PublicInternalLeafImpl));
        CollectionAssert.DoesNotContain(matches, typeof(InternalLeafImpl));
    }

    [TestMethod]
    public void MissingContractPreservesNullAndExplicitThrowBehavior()
    {
        Assert.IsNull(typeof(object).GetDerivedIMappable());
        Assert.ThrowsExactly<InvalidOperationException>(() => typeof(object).GetDerivedIMappable(true));
    }

    private abstract class ProbeBase : OPMappableImpl
    {
        protected ProbeBase() { ContractDuringBaseConstruction = DerivedOnePageInterface; }
        public Type? ContractDuringBaseConstruction { get; }
    }

    private sealed class PublicLeafImpl : ProbeBase, IPublicLeaf { }
    private sealed class InternalLeafImpl : ProbeBase, IInternalLeaf { }
}