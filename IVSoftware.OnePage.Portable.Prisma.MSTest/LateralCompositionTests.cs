using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Common;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.StdImpl;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.MSTest;

[TestClass]
public sealed class LateralCompositionTests
{
    public enum Identity { Component }

    [TestMethod]
    public void ConcretePlatformConstructionDiscoversOnePortableCounterpart()
    {
        var portableBefore = CompositionDiscoveryViewImpl.ConstructionCount;
        var platformBefore = CompositionDiscoveryView.ConstructionCount;
        var previews = 0;
        Framework.PreviewType += Preview;
        try
        {
            var platform = new CompositionDiscoveryView();
            var portable = (CompositionDiscoveryViewImpl)platform.PortableContext!;

            Assert.AreEqual(1, previews);
            Assert.AreEqual(portableBefore + 1, CompositionDiscoveryViewImpl.ConstructionCount);
            Assert.AreEqual(platformBefore + 1, CompositionDiscoveryView.ConstructionCount);
            Assert.AreSame(platform, portable.PlatformContext);
            Assert.AreSame(portable, platform.PortableContext);
            Assert.AreSame(platform.MappableContext, portable.MappableContext);
            Assert.AreSame(platform.XOP, portable.XOP);
        }
        finally
        {
            Framework.PreviewType -= Preview;
        }

        void Preview(object? sender, PreviewTypeEventArgs e)
        {
            if (e.OnePageDerivedType != typeof(ICompositionDiscoveryView)) return;
            previews++;
            Assert.AreEqual(typeof(CompositionDiscoveryView), e.BestUI);
            Assert.AreEqual(typeof(CompositionDiscoveryViewImpl), e.BestImpl);
        }
    }

    [TestMethod]
    public void PortableRoleConstructionDiscoversOnePlatformCounterpart()
    {
        var portableBefore = CompositionDiscoveryViewImpl.ConstructionCount;
        var platformBefore = CompositionDiscoveryView.ConstructionCount;
        var previews = 0;
        Framework.PreviewType += Preview;
        try
        {
            ICompositionDiscoveryView role = new CompositionDiscoveryViewImpl();
            var portable = (CompositionDiscoveryViewImpl)role;
            var platform = (CompositionDiscoveryView)portable.PlatformContext!;

            Assert.AreEqual(1, previews);
            Assert.AreEqual(portableBefore + 1, CompositionDiscoveryViewImpl.ConstructionCount);
            Assert.AreEqual(platformBefore + 1, CompositionDiscoveryView.ConstructionCount);
            Assert.AreSame(portable, platform.PortableContext);
            Assert.AreSame(platform, portable.PlatformContext);
            Assert.AreSame(portable.MappableContext, platform.MappableContext);
            Assert.AreSame(role.XOP, platform.XOP);
        }
        finally
        {
            Framework.PreviewType -= Preview;
        }

        void Preview(object? sender, PreviewTypeEventArgs e)
        {
            if (e.OnePageDerivedType != typeof(ICompositionDiscoveryView)) return;
            previews++;
            Assert.AreEqual(typeof(CompositionDiscoveryView), e.BestUI);
            Assert.AreEqual(typeof(CompositionDiscoveryViewImpl), e.BestImpl);
        }
    }

    [TestMethod]
    public void PortableFirstRetainsOwnerAndOriginalBinding()
    {
        var owner = new OnePageMappableImpl();
        var portable = new PortableEndpoint(owner);
        owner.XOP.SetBoundAttributeValue(owner, "endpoint");
        var binding = owner.XOP.Attribute("endpoint");

        var platform = new PlatformEndpoint(portable);

        AssertPair(owner, portable, platform);
        Assert.AreSame(binding, portable.XOP.ReverseLookupXBA(portable));
        Assert.AreSame(platform, ((XBoundAttribute)binding!).Tag);
        Assert.AreEqual(1, owner.XOP.Attributes().OfType<XBoundAttribute>()
            .Count(attribute => attribute.Tag is IOnePageMappable));
    }

    [TestMethod]
    public void PlatformFirstRetainsOwnerAndOriginalBinding()
    {
        var owner = new OnePageMappableImpl();
        var platform = new PlatformEndpoint(owner);
        owner.XOP.SetBoundAttributeValue(platform, "endpoint");
        var binding = owner.XOP.Attribute("endpoint");

        var portable = new PortableEndpoint(platform);

        AssertPair(owner, portable, platform);
        Assert.AreSame(binding, portable.XOP.ReverseLookupXBA(portable));
        Assert.AreEqual(1, owner.XOP.Attributes().OfType<XBoundAttribute>()
            .Count(attribute => attribute.Tag is IOnePageMappable));
    }

    [TestMethod]
    public void EachOriginCrossesOnceWithItsOriginalSenderAndMarker()
    {
        var portable = new PortableEndpoint(new OnePageMappableImpl());
        var platform = new PlatformEndpoint(portable);
        var portableEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        var platformEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        portable.PropertyChanged += (sender, e) => portableEvents.Add((sender, e));
        platform.PropertyChanged += (sender, e) => platformEvents.Add((sender, e));

        portable.Notify("PortableEdit");
        platform.Notify("PlatformEdit");

        Assert.HasCount(2, portableEvents);
        Assert.HasCount(2, platformEvents);
        Assert.IsInstanceOfType<PortablePropertyChangedEventArgs>(portableEvents[0].Args);
        Assert.IsInstanceOfType<PlatformPropertyChangedEventArgs>(platformEvents[1].Args);
        Assert.AreSame(portable, platformEvents[0].Sender);
        Assert.AreSame(platform, portableEvents[1].Sender);
        Assert.AreSame(portableEvents[0].Args, platformEvents[0].Args);
        Assert.AreSame(platformEvents[1].Args, portableEvents[1].Args);
    }

    [TestMethod]
    public void ReentryIsSuppressedWhileDependentPropertyStillFlows()
    {
        var portable = new PortableEndpoint(new OnePageMappableImpl());
        var platform = new PlatformEndpoint(portable);
        var names = new List<string?>();
        portable.PropertyChanged += (_, e) =>
        {
            names.Add(e.PropertyName);
            if (e.PropertyName == "First")
            {
                ((IOnePageLateral)portable).RaisePortablePropertyChanged((PlatformPropertyChangedEventArgs)e);
                platform.Notify("Dependent");
            }
        };

        platform.Notify("First");

        CollectionAssert.AreEqual(new[] { "First", "Dependent" }, names);
    }

    [TestMethod]
    public void OwnerChangesPublishOnceAndModelAdmissionRemainsShared()
    {
        var owner = new OnePageMappableImpl();
        var portable = new PortableEndpoint(owner);
        var platform = new PlatformEndpoint(portable);
        var portableCount = 0;
        var platformCount = 0;
        portable.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(owner.OnePageId)) portableCount++; };
        platform.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(owner.OnePageId)) platformCount++; };

        platform.OnePageId = Identity.Component;
        var parent = new XElement("model");
        platform.PXOP = parent;

        Assert.AreEqual(1, portableCount);
        Assert.AreEqual(1, platformCount);
        Assert.AreEqual(Identity.Component, portable.OnePageId);
        Assert.AreSame(parent, owner.XOP.Parent);
        AssertPair(owner, portable, platform);
    }

    [TestMethod]
    public void ReplacementRetainsBindingAndRetiresBothOldSubscriptions()
    {
        var portable = new PortableEndpoint(new OnePageMappableImpl());
        var retired = new PlatformEndpoint(portable);
        var binding = portable.XOP.ReverseLookupXBA(portable);
        var replacement = new PlatformEndpoint(portable);
        var retiredCount = 0;
        var replacementCount = 0;
        var portableCount = 0;
        retired.PropertyChanged += (_, _) => retiredCount++;
        replacement.PropertyChanged += (_, _) => replacementCount++;
        portable.PropertyChanged += (_, _) => portableCount++;

        ((IOnePageLateral)portable).PlatformContext = replacement;
        ((IOnePageLateral)replacement).PortableContext = portable;
        retired.Notify("RetiredEdit");
        portable.Notify("CurrentEdit");

        Assert.AreEqual(1, retiredCount); // Its local notification only.
        Assert.AreEqual(1, replacementCount);
        Assert.AreEqual(1, portableCount);
        Assert.AreSame(binding, portable.XOP.ReverseLookupXBA(portable));
        Assert.AreSame(replacement, binding!.Tag);
        AssertPair(portable.MappableContext, portable, replacement);
    }

    [TestMethod]
    public void ConflictingOwnerIsRejectedBeforeReferencesOrBindingChange()
    {
        var portable = new PortableEndpoint(new OnePageMappableImpl());
        var platform = new PlatformEndpoint(portable);
        var binding = portable.XOP.ReverseLookupXBA(portable);
        var otherPortable = new PortableEndpoint(new OnePageMappableImpl());
        var otherPlatform = new PlatformEndpoint(otherPortable);

        Assert.ThrowsExactly<EUDContractException>(() => ((IOnePageLateral)portable).PlatformContext = otherPlatform);
        Assert.ThrowsExactly<EUDContractException>(() => ((IOnePageLateral)platform).PortableContext = otherPortable);

        AssertPair(portable.MappableContext, portable, platform);
        AssertPair(otherPortable.MappableContext, otherPortable, otherPlatform);
        Assert.AreSame(binding, portable.XOP.ReverseLookupXBA(portable));
        Assert.AreSame(platform, binding!.Tag);
    }

    [TestMethod]
    public void IndependentOwnersAreNotReconciledMerelyBecauseTheyShareAnXop()
    {
        var owner = new OnePageMappableImpl();
        var portable = new PortableEndpoint(owner);
        var unrelatedOwner = new OnePageMappableImpl(owner.XOP);
        var platform = new PlatformEndpoint(unrelatedOwner);

        Assert.ThrowsExactly<EUDContractException>(() => ((IOnePageLateral)portable).PlatformContext = platform);
        Assert.IsNull(portable.PlatformContext);
        Assert.IsNull(platform.PortableContext);
        Assert.AreSame(owner, portable.MappableContext);
        Assert.AreSame(unrelatedOwner, platform.MappableContext);
    }

    private static void AssertPair(OnePageMappableImpl owner, PortableEndpoint portable, PlatformEndpoint platform)
    {
        Assert.AreSame(owner, portable.MappableContext);
        Assert.AreSame(owner, platform.MappableContext);
        Assert.AreSame(portable, portable.PortableContext);
        Assert.AreSame(portable, platform.PortableContext);
        Assert.AreSame(platform, portable.PlatformContext);
        Assert.AreSame(platform, platform.PlatformContext);
        Assert.AreSame(owner.XOP, portable.XOP);
        Assert.AreSame(owner.XOP, platform.XOP);
        Assert.AreEqual(owner.OnePageId, portable.OnePageId);
        Assert.AreEqual(owner.OnePageId, platform.OnePageId);
    }

    private sealed class PortableEndpoint : OnePageLateralImpl, IOnePagePortableContext
    {
        public PortableEndpoint(OnePageMappableImpl owner) : base(owner) { }
        public PortableEndpoint(IOnePagePlatformContext platform) : base(platform) { }

        public void Notify(string propertyName) => OnPropertyChanged(propertyName);

        void IOnePagePortableContext.OnPlatformPropertyChanged(PlatformPropertyChangedEventArgs e)
            => ((IOnePageLateral)this).RaisePortablePropertyChanged(e);
    }

    private sealed class PlatformEndpoint : OnePageLateralImpl, IOnePagePlatformContext
    {
        public PlatformEndpoint(OnePageMappableImpl owner) : base(owner) { }
        public PlatformEndpoint(IOnePagePortableContext portable) : base(portable) { }

        public void Notify(string propertyName) => OnPropertyChanged(propertyName);
    }

    public interface ICompositionDiscoveryView : IOnePageMappable { }

    public sealed class CompositionDiscoveryViewImpl : OnePageLateralImpl, IOnePagePortableContext, ICompositionDiscoveryView
    {
        public static int ConstructionCount { get; private set; }

        public CompositionDiscoveryViewImpl() => ConstructionCount++;
        public CompositionDiscoveryViewImpl(IOnePagePlatformContext platform) : base(platform) => ConstructionCount++;

        void IOnePagePortableContext.OnPlatformPropertyChanged(PlatformPropertyChangedEventArgs e)
            => ((IOnePageLateral)this).RaisePortablePropertyChanged(e);
    }

    public sealed class CompositionDiscoveryView : OnePageLateralImpl, IOnePagePlatformContext, ICompositionDiscoveryView
    {
        public static int ConstructionCount { get; private set; }

        public CompositionDiscoveryView() => ConstructionCount++;
        public CompositionDiscoveryView(IOnePagePortableContext portable) : base(portable) => ConstructionCount++;
    }
}
