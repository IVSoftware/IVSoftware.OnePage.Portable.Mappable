using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Interface.Mappable.Events;
using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Events;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Verifies direct portable ownership, bilateral attachment and explicit event dispatch.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - The platform fixture retains the direct mappable Impl around its actual XOP.
/// </remarks>
[TestClass]
[DoNotParallelize]
public sealed class Nemesis_MappableLifecycleTests
{
    private enum Identity { ComponentPayload }

    [TestMethod]
    public void EachConstructionDirectionRetainsOnePortableOwnerAndItsXop()
    {
        var portableCount = NemesisPlatformLateralImpl.ConstructionCount;
        var platformCount = NemesisPlatformLateral.ConstructionCount;
        var previews = new List<Type?>();
        Framework.PreviewType += Preview;
        try
        {
            var platformFirst = new NemesisPlatformLateral();
            var platformFirstImpl = (NemesisPlatformLateralImpl)platformFirst.PortableContext;
            AssertPair(platformFirstImpl, platformFirst);
            Assert.IsEmpty(previews, "The platform constructor knows the portable type.");

            var portableFirst = new NemesisPlatformLateralImpl();
            Assert.IsInstanceOfType<NemesisPlatformLateral>(portableFirst.PlatformContext);
            AssertPair(portableFirst, (NemesisPlatformLateral)portableFirst.PlatformContext);

            CollectionAssert.AreEqual(new[] { typeof(NemesisPlatformLateral) }, previews);
            Assert.AreEqual(portableCount + 2, NemesisPlatformLateralImpl.ConstructionCount);
            Assert.AreEqual(platformCount + 2, NemesisPlatformLateral.ConstructionCount);
            Assert.AreNotSame(platformFirstImpl, portableFirst);
            Assert.AreNotSame(platformFirstImpl.XOP, portableFirst.XOP);
        }
        finally
        {
            Framework.PreviewType -= Preview;
        }

        void Preview(object? sender, PreviewTypeEventArgs e) => previews.Add(e.BestUI);

        static void AssertPair(OPMappableImpl portable, IOnePagePlatformContext platform)
        {
            Assert.AreSame(portable, portable.PortableContext);
            Assert.AreSame(portable, platform.PortableContext);
            Assert.AreSame(portable, ((IOnePageMappable)platform).PortableContext);
            Assert.AreSame(platform, portable.PlatformContext);
            Assert.AreSame(platform, platform.PlatformContext);
            Assert.AreSame(portable.XOP, platform.XOP);
            Assert.AreSame(portable.PXOP, platform.PXOP);
            Assert.AreSame(portable.OnePageId, platform.OnePageId);
        }
    }

    [TestMethod]
    public void IdentityReadsPreserveStoredEnumXmlAndNotifications()
    {
        var portable = new Nemesis_MappableImpl();
        var identity = portable.OnePageId;
        var xop = portable.XOP;
        var snapshot = xop.ToString(SaveOptions.DisableFormatting);
        var propertyChanges = 0;
        var xmlChanges = 0;
        portable.PropertyChanged += (_, _) => propertyChanges++;
        xop.Changing += (_, _) => xmlChanges++;
        xop.Changed += (_, _) => xmlChanges++;
        var autoMarkerBefore = Framework.GetAutoIncrementUINT();

        for (var index = 0; index < 32; index++)
            Assert.AreSame(identity, portable.OnePageId);

        var autoMarkerAfter = Framework.GetAutoIncrementUINT();
        Assert.AreEqual(unchecked(autoMarkerBefore + 1), autoMarkerAfter,
            "Reading the identity must not allocate another auto ID.");
        Assert.AreSame(xop, portable.XOP);
        Assert.AreEqual(snapshot, xop.ToString(SaveOptions.DisableFormatting));
        Assert.AreEqual(0, propertyChanges);
        Assert.AreEqual(0, xmlChanges);
    }

    [TestMethod]
    public void NativeAndPortableOriginsCrossTheDirectPairOnceAfterSamePeerAssignment()
    {
        var platform = new NemesisPlatformLateral();
        var portable = (NemesisPlatformLateralImpl)platform.PortableContext;
        var portableEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        var platformEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        portable.PropertyChanged += (sender, e) => portableEvents.Add((sender, e));
        platform.PropertyChanged += (sender, e) => platformEvents.Add((sender, e));

        ((IOnePagePortableContext)portable).PlatformContext = platform;
        ((IOnePagePlatformContext)platform).PortableContext = portable;
        platform.Emit("Native");
        portable.Emit("Portable");

        const string expected = """
            PlatformPropertyChangedEventArgs:Native
            PortablePropertyChangedEventArgs:Portable
            """;
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), Snapshot(portableEvents));
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), Snapshot(platformEvents));
        Assert.AreSame(platform, portableEvents[0].Sender);
        Assert.AreSame(platform, platformEvents[0].Sender);
        Assert.AreSame(portable, portableEvents[1].Sender);
        Assert.AreSame(portable, platformEvents[1].Sender);
        Assert.AreSame(portableEvents[0].Args, platformEvents[0].Args);
        Assert.AreSame(portableEvents[1].Args, platformEvents[1].Args);

        static string Snapshot(IEnumerable<(object? Sender, PropertyChangedEventArgs Args)> events)
            => string.Join("\n", events.Select(entry => $"{entry.Args.GetType().Name}:{entry.Args.PropertyName}"));
    }

    [TestMethod]
    public void PlatformFirstPciFollowsReplacementDetachmentAndReattachment()
    {
        var original = new NemesisPlatformLateral();
        var portable = (NemesisPlatformLateralImpl)original.PortableContext;
        var portableRole = (IOnePagePortableContext)portable;
        var xop = portable.XOP;
        var originalEvents = new List<string>();
        var replacementEvents = new List<string>();
        var portableEvents = new List<string>();
        original.PropertyChanged += (_, e) => Record(originalEvents, e);
        portable.PropertyChanged += (_, e) => Record(portableEvents, e);

        original.Emit("OriginalNative");
        portable.Emit("OriginalPortable");

        var replacement = new NemesisPlatformLateral(portable);
        replacement.PropertyChanged += (_, e) => Record(replacementEvents, e);
        Assert.AreSame(replacement, portable.PlatformContext);
        Assert.AreSame(portable, replacement.PortableContext);

        original.Emit("RetiredNative");
        replacement.Emit("ReplacementNative");
        portable.Emit("ReplacementPortable");

        portableRole.PlatformContext = null;
        Assert.IsNull(portable.PlatformContext);
        replacement.Emit("DetachedNative");
        portable.Emit("DetachedPortable");

        portableRole.PlatformContext = original;
        portableRole.PlatformContext = original;
        Assert.AreSame(original, portable.PlatformContext);
        Assert.AreSame(portable, original.PortableContext);
        Assert.AreSame(xop, original.XOP);
        Assert.AreSame(xop, portable.XOP);

        original.Emit("ReattachedNative");
        portable.Emit("ReattachedPortable");

        Assert.AreEqual("""
            PlatformPropertyChangedEventArgs:OriginalNative
            PortablePropertyChangedEventArgs:OriginalPortable
            PlatformPropertyChangedEventArgs:RetiredNative
            PortablePropertyChangedEventArgs:PlatformContext
            PlatformPropertyChangedEventArgs:ReattachedNative
            PortablePropertyChangedEventArgs:ReattachedPortable
            """.ReplaceLineEndings("\n"), string.Join("\n", originalEvents));
        Assert.AreEqual("""
            PlatformPropertyChangedEventArgs:ReplacementNative
            PortablePropertyChangedEventArgs:ReplacementPortable
            PlatformPropertyChangedEventArgs:DetachedNative
            """.ReplaceLineEndings("\n"), string.Join("\n", replacementEvents));
        Assert.AreEqual("""
            PlatformPropertyChangedEventArgs:OriginalNative
            PortablePropertyChangedEventArgs:OriginalPortable
            PortablePropertyChangedEventArgs:PlatformContext
            PlatformPropertyChangedEventArgs:ReplacementNative
            PortablePropertyChangedEventArgs:ReplacementPortable
            PortablePropertyChangedEventArgs:PlatformContext
            PortablePropertyChangedEventArgs:DetachedPortable
            PortablePropertyChangedEventArgs:PlatformContext
            PlatformPropertyChangedEventArgs:ReattachedNative
            PortablePropertyChangedEventArgs:ReattachedPortable
            """.ReplaceLineEndings("\n"), string.Join("\n", portableEvents));

        static void Record(List<string> events, PropertyChangedEventArgs e)
            => events.Add($"{e.GetType().Name}:{e.PropertyName}");
    }

    [TestMethod]
    public void ComponentDispatchPreservesSenderArgumentsRecognitionAndNoReplayOrFrameworkBroadcast()
    {
        var portable = new Nemesis_MappableImpl();
        var identity = portable.OnePageId;
        var xmlBefore = portable.XOP.ToString(SaveOptions.DisableFormatting);
        var sender = new object();
        var typed = new CreateComponentEventArgs(Identity.ComponentPayload);
        var named = new EventArgs();
        var both = new CreateComponentEventArgs(Identity.ComponentPayload);
        var unknown = new EventArgs();
        var observed = new List<(object? Sender, EventArgs Args)>();
        var broadcasts = new List<EventArgs>();
        EventHandler receiver = (actualSender, e) => observed.Add((actualSender, e));
        portable.CreateComponent += receiver;
        Framework.FrameworkEventRaised += OnBroadcast;
        try
        {
            Assert.IsEmpty(observed, "Subscribing after construction has no initialization catch-up.");
            Assert.AreSame(typed, portable.RaiseEvent(sender, typed, null, out var typedHandled));
            Assert.IsTrue(typedHandled);
            Assert.AreSame(named, portable.RaiseEvent(sender, named, MappableEventType.CreateComponent, out var namedHandled));
            Assert.IsTrue(namedHandled);
            Assert.AreSame(both, portable.RaiseEvent(sender, both, MappableEventType.CreateComponent, out var bothHandled));
            Assert.IsTrue(bothHandled);
            Assert.AreSame(unknown, portable.RaiseEvent(sender, unknown, null, out var unknownHandled));
            Assert.IsFalse(unknownHandled);
            Assert.HasCount(3, observed, "Matching both route forms must invoke the event only once.");
            Assert.AreSame(typed, observed[0].Args);
            Assert.AreSame(named, observed[1].Args);
            Assert.AreSame(both, observed[2].Args);
            Assert.IsTrue(observed.All(observation => ReferenceEquals(sender, observation.Sender)));
            Assert.AreSame(identity, portable.OnePageId);
            Assert.AreEqual(xmlBefore, portable.XOP.ToString(SaveOptions.DisableFormatting));

            portable.CreateComponent -= receiver;
            portable.RaiseEvent(sender, typed, null, out var unsubscribedHandled);
            Assert.IsTrue(unsubscribedHandled, "Handled denotes route recognition even without subscribers.");
            Assert.HasCount(3, observed);
            Assert.IsEmpty(broadcasts, "Instance dispatch must not be promoted into the separate static Framework stream.");
        }
        finally
        {
            portable.CreateComponent -= receiver;
            Framework.FrameworkEventRaised -= OnBroadcast;
        }

        void OnBroadcast(object? actualSender, EventArgs e) => broadcasts.Add(e);
    }
}
