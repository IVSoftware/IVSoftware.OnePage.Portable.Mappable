using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using static IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests.Nemesis_MappableLifecycleFixtures;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests;

/// <summary>
/// Nemesis-generated verification of real mappable identity phases, bilateral binding and explicit event dispatch.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - XML/event snapshots are paired with reference-identity and subscription assertions.
/// - Documented early-construction timing is characterized without assuming full derived-object readiness.
/// </remarks>
[TestClass]
[DoNotParallelize]
public sealed class Nemesis_MappableLifecycleTests
{
    [TestMethod]
    public void BothConstructionDirectionsRetainOnePortableAndOneOriginalPeerAttribute()
    {
        var portableCount = PortableConstructionCount;
        var platformCount = PlatformConstructionCount;
        var fromPortable = new NemesisLifecycleBilateralImpl();
        Assert.AreEqual(portableCount + 1, PortableConstructionCount);
        Assert.AreEqual(platformCount + 1, PlatformConstructionCount);
        var portableStartedPlatform = (NemesisLifecycleBilateral)fromPortable.PlatformContext!;
        VerifyPair(fromPortable, portableStartedPlatform);

        portableCount = PortableConstructionCount;
        platformCount = PlatformConstructionCount;
        var fromPlatform = new NemesisLifecycleBilateral();
        Assert.AreEqual(portableCount + 1, PortableConstructionCount);
        Assert.AreEqual(platformCount + 1, PlatformConstructionCount);
        var platformStartedPortable = (NemesisLifecycleBilateralImpl)fromPlatform.PortableContext;
        VerifyPair(platformStartedPortable, fromPlatform);

        Assert.AreNotSame(fromPortable, platformStartedPortable);
        Assert.AreNotSame(fromPortable.XOP, platformStartedPortable.XOP);
        const string expected = "initializing:enter:platform=True\n"
            + "xml:Add:opid\n"
            + "property:OnePageId:Chosen\n"
            + "initializing:event:Chosen:Chosen\n"
            + "initializing:after-base:Chosen:SubscriberProposal\n"
            + "initialized:enter:Chosen\n"
            + "initialized:event:Chosen:Chosen\n"
            + "initialized:return\n"
            + "constructor:body:Chosen";
        Assert.AreEqual(expected, string.Join("\n", fromPortable.Trace));
        Assert.AreEqual(expected, string.Join("\n", platformStartedPortable.Trace));
        Assert.AreEqual(Identity.SubscriberProposal, fromPortable.InitializingArguments!.OnePageId);
        Assert.AreEqual(Identity.Chosen, fromPortable.OnePageId,
            "Subscriber-only edits after base application are not an additional identity commit.");
        Assert.AreEqual(0, fromPortable.CreationEventsDuringConstruction);
        Assert.AreEqual(0, platformStartedPortable.CreationEventsDuringConstruction);

        static void VerifyPair(NemesisLifecycleBilateralImpl portable, NemesisLifecycleBilateral platform)
        {
            Assert.AreSame(portable, portable.PortableContext);
            Assert.AreSame(portable, platform.PortableContext);
            Assert.AreSame(platform, portable.PlatformContext);
            Assert.AreSame(platform, platform.PlatformContext);
            Assert.AreSame(portable.XOP, platform.XOP);
            Assert.AreSame(platform.OriginalBinding, portable.XOP.ReverseLookupXBA(portable));
            Assert.AreSame(platform, platform.OriginalBinding.Tag);
            Assert.AreSame(portable.XOP, platform.OriginalBinding.Parent);
            Assert.AreEqual(1, portable.XOP.Attributes().OfType<XBoundAttribute>()
                .Count(attribute => attribute.Tag is IOnePageMappable));
            Assert.AreEqual(Identity.Chosen, portable.XOP.ToOPID());
        }
    }

    [TestMethod]
    public void IdentityReadsPreserveStoredEnumBindingXmlAndNotifications()
    {
        var portable = new NemesisLifecycleBilateralImpl();
        var identity = portable.OnePageId;
        var xop = portable.XOP;
        var idAttribute = (XBoundAttribute)xop.Attribute("opid")!;
        var peerAttribute = xop.ReverseLookupXBA(portable);
        var snapshot = xop.ToString(SaveOptions.DisableFormatting);
        var trace = string.Join("\n", portable.Trace);
        var propertyChanges = 0;
        var xmlChanges = 0;
        portable.PropertyChanged += (_, _) => propertyChanges++;
        xop.Changing += (_, _) => xmlChanges++;
        xop.Changed += (_, _) => xmlChanges++;
        var autoMarkerBefore = Framework.GetAutoIncrementUINT();
        var portableCount = PortableConstructionCount;
        var platformCount = PlatformConstructionCount;

        for (var index = 0; index < 32; index++)
            Assert.AreSame(identity, portable.OnePageId);

        var autoMarkerAfter = Framework.GetAutoIncrementUINT();
        Assert.AreEqual(unchecked(autoMarkerBefore + 1), autoMarkerAfter,
            "Identity reads must not allocate auto IDs between the two explicit marker allocations.");
        Assert.AreEqual(portableCount, PortableConstructionCount);
        Assert.AreEqual(platformCount, PlatformConstructionCount);
        Assert.AreSame(xop, portable.XOP);
        Assert.AreSame(idAttribute, xop.Attribute("opid"));
        Assert.AreSame(identity, idAttribute.Tag);
        Assert.AreSame(peerAttribute, xop.ReverseLookupXBA(portable));
        Assert.AreEqual(snapshot, xop.ToString(SaveOptions.DisableFormatting));
        Assert.AreEqual(trace, string.Join("\n", portable.Trace));
        Assert.AreEqual(0, propertyChanges);
        Assert.AreEqual(0, xmlChanges);
    }

    [TestMethod]
    public void PostBaseIdentityChoiceOccursAfterInitializingEventButBeforeCompletion()
    {
        var platform = new NemesisLifecycleReplacement();
        var portable = new NemesisLifecycleAfterBaseImpl(platform);
        platform.Attach(portable);
        string expected = "initializing:enter\n"
            + "initializing:event:auto=True\n"
            + "initializing:after-base:auto=True\n"
            + "initializing:after-choice:AfterBaseChoice\n"
            + "initialized:event:AfterBaseChoice:AfterBaseChoice\n"
            + "constructor:body:AfterBaseChoice";
        Assert.AreEqual(expected, string.Join("\n", portable.Trace));
        Assert.IsTrue(portable.IdentitySeenInInitializingEvent!.IsAuto());
        Assert.AreEqual(Identity.AfterBaseChoice, portable.OnePageId);
        Assert.AreEqual(Identity.AfterBaseChoice, portable.XOP.ToOPID());
        var lateInitializing = 0;
        var lateInitialized = 0;
        portable.IdentityInitializing += (_, _) => lateInitializing++;
        portable.IdentityInitialized += (_, _) => lateInitialized++;
        Assert.AreEqual(0, lateInitializing);
        Assert.AreEqual(0, lateInitialized);
    }

    [TestMethod]
    public void PlatformReplacementRetagsOriginalAttributeAndTransfersNotificationOwnership()
    {
        var portable = new NemesisLifecycleBilateralImpl();
        var oldPlatform = (NemesisLifecycleBilateral)portable.PlatformContext!;
        var binding = oldPlatform.OriginalBinding;
        var snapshot = portable.XOP.ToString(SaveOptions.DisableFormatting);
        var observed = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        portable.PropertyChanged += (sender, e) => observed.Add((sender, e));
        var constructionCount = PortableConstructionCount;
        oldPlatform.Emit("OldBefore");

        var replacement = new NemesisLifecycleReplacement(portable);
        ((IOnePageLateral)portable).PlatformContext = replacement;
        oldPlatform.Emit("OldAfter");
        replacement.Emit("NewAfter");
        ((IOnePageLateral)portable).PlatformContext = replacement;

        string actual = string.Join("\n", observed.Select(observation =>
            $"{(ReferenceEquals(observation.Sender, portable) ? "portable" : "platform")}:{observation.Args.PropertyName}:{observation.Args.GetType().Name}"));
        string expected = "platform:OldBefore:PlatformPropertyChangedEventArgs\n"
            + "portable:PlatformContext:PortablePropertyChangedEventArgs\n"
            + "platform:NewAfter:PlatformPropertyChangedEventArgs";
        Assert.AreEqual(expected, actual);
        Assert.AreSame(oldPlatform, observed[0].Sender);
        Assert.AreSame(replacement, observed[2].Sender);
        Assert.AreEqual(constructionCount, PortableConstructionCount);
        Assert.AreSame(portable, replacement.PortableContext);
        Assert.AreSame(replacement, portable.PlatformContext);
        Assert.AreSame(binding, portable.XOP.ReverseLookupXBA(portable));
        Assert.AreSame(replacement, binding.Tag);
        Assert.AreEqual(1, portable.XOP.Attributes().OfType<XBoundAttribute>()
            .Count(attribute => attribute.Tag is IOnePageMappable));
        Assert.AreEqual(snapshot, portable.XOP.ToString(SaveOptions.DisableFormatting),
            "Retagging changes the live peer reference while preserving the original attribute and its XML text.");
    }

    [TestMethod]
    public void ComponentDispatchPreservesSenderArgumentsRecognitionAndNoReplayOrFrameworkBroadcast()
    {
        var portable = new NemesisLifecycleBilateralImpl();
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
            Assert.AreEqual(0, observed.Count, "Subscribing after construction has no initialization catch-up.");
            Assert.AreSame(typed, portable.RaiseEvent(sender, typed, null, out var typedHandled));
            Assert.IsTrue(typedHandled);
            Assert.AreSame(named, portable.RaiseEvent(sender, named, MappableEventType.CreateComponent, out var namedHandled));
            Assert.IsTrue(namedHandled);
            Assert.AreSame(both, portable.RaiseEvent(sender, both, MappableEventType.CreateComponent, out var bothHandled));
            Assert.IsTrue(bothHandled);
            Assert.AreSame(unknown, portable.RaiseEvent(sender, unknown, null, out var unknownHandled));
            Assert.IsFalse(unknownHandled);
            Assert.AreEqual(3, observed.Count, "Matching both route forms must invoke the event only once.");
            Assert.AreSame(typed, observed[0].Args);
            Assert.AreSame(named, observed[1].Args);
            Assert.AreSame(both, observed[2].Args);
            Assert.IsTrue(observed.All(observation => ReferenceEquals(sender, observation.Sender)));
            Assert.AreEqual(Identity.Chosen, portable.OnePageId);
            Assert.AreEqual(Identity.Chosen, portable.XOP.ToOPID());

            portable.CreateComponent -= receiver;
            portable.RaiseEvent(sender, typed, null, out var unsubscribedHandled);
            Assert.IsTrue(unsubscribedHandled, "Handled denotes route recognition even without subscribers.");
            Assert.AreEqual(3, observed.Count);
            Assert.AreEqual(0, broadcasts.Count, "Instance dispatch must not be promoted into the separate static Framework stream.");
        }
        finally
        {
            portable.CreateComponent -= receiver;
            Framework.FrameworkEventRaised -= OnBroadcast;
        }

        void OnBroadcast(object? actualSender, EventArgs e) => broadcasts.Add(e);
    }
}
