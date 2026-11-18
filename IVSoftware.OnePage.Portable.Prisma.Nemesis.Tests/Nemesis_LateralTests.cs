using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Prisma.Nemesis.Fixtures;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests;

/// <summary>
/// Verifies portable execution, reciprocal construction, and the lifetime of lateral notifications.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
[TestClass]
public sealed class Nemesis_LateralTests
{
    [TestMethod]
    public void PortableExecutionAndBothConstructionDirectionsRetainOnePair()
    {
        Nemesis_DiscoveredPeer.CreationCount = 0;
        localSubtestHeadless();
        localSubtestPortableFirst();
        localSubtestPlatformFirst();
        localSubtestDeclaredIdentityLifecycle();

        #region S U B T E S T S
        void localSubtestHeadless()
        {
            var portable = new Nemesis_HeadlessImpl();
            Assert.AreSame(portable, portable.PortableContext);
            Assert.IsNull(portable.PlatformContext);
            Assert.IsTrue(portable.OnePageId.IsAuto());
            Assert.AreEqual(portable.OnePageId, portable.XOP.ToOPID());
            Assert.AreSame(portable.XOP, portable.PXOP);
            Assert.IsNull(portable.XOP.Parent);
            Assert.IsNull(portable.DKL);
            Assert.HasCount(1, portable.XOP.Attributes().OfType<XBoundAttribute>()
                .Where(attribute => ReferenceEquals(attribute.Tag, portable)));
        }

        void localSubtestPortableFirst()
        {
            var portable = new Nemesis_DiscoveredPeerImpl();
            Assert.IsNotNull(portable.PlatformContext);
            Assert.AreEqual(typeof(Nemesis_DiscoveredPeer), portable.PlatformContext.GetType(),
                "A differently named subclass must not replace the exact conventional match.");
            Assert.AreSame(portable, portable.PlatformContext.PortableContext);
            Assert.AreSame(portable.XOP, portable.PlatformContext.XOP);
            Assert.AreSame(portable.PlatformContext, portable.XOP.To<IOnePagePlatformContext>());
            Assert.HasCount(1, portable.XOP.Attributes().OfType<XBoundAttribute>()
                .Where(attribute => attribute.Tag is IOnePageMappable));
            Assert.AreEqual(1, Nemesis_DiscoveredPeer.CreationCount);
        }

        void localSubtestPlatformFirst()
        {
            var platform = new Nemesis_DiscoveredPeer();
            Assert.IsInstanceOfType<Nemesis_DiscoveredPeerImpl>(platform.PortableContext);
            Assert.AreSame(platform, platform.PortableContext!.PlatformContext);
            Assert.AreSame(platform.XOP, platform.PortableContext.XOP);
            Assert.AreSame(platform, platform.XOP.To<IOnePagePlatformContext>());
            Assert.AreEqual(2, Nemesis_DiscoveredPeer.CreationCount,
                "Platform-first construction must not discover or allocate a second platform peer.");
        }

        void localSubtestDeclaredIdentityLifecycle()
        {
            var portable = new Nemesis_DeclaredImpl();
            Assert.AreEqual(NemesisIdentity.Home, portable.OnePageId);
            Assert.AreEqual(NemesisIdentity.Home, portable.XOP.ToOPID());
            CollectionAssert.AreEqual(new[] { "initializing:Home", "initialized:Home" }, portable.Lifecycle);
        }
        #endregion S U B T E S T S
    }

    [TestMethod]
    public void AttachmentReplacementAndFeedbackPreserveTheCurrentNotificationOwner()
    {
        var portable = new Nemesis_HeadlessImpl();
        var first = new Nemesis_ManualPlatform(portable);
        var current = new Nemesis_ManualPlatform(portable);
        var received = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        portable.PropertyChanged += (sender, e) => received.Add((sender, e));

        portable.PlatformContext = first;
        var binding = portable.XOP.Attributes().OfType<XBoundAttribute>()
            .Single(attribute => ReferenceEquals(attribute.Tag, first));
        received.Clear();
        first.Publish("First");
        Assert.HasCount(1, received);
        Assert.AreSame(first, received[0].Sender);
        Assert.IsInstanceOfType<PlatformPropertyChangedEventArgs>(received[0].Args);
        Assert.AreEqual(1, first.SubscriberCount);

        portable.PlatformContext = first;
        first.Publish(new PortablePropertyChangedEventArgs(portable, "Echo"));
        Assert.HasCount(1, received, "Benign attachment and a returned portable marker must not produce another notification.");
        Assert.AreEqual(1, first.SubscriberCount);

        portable.PlatformContext = current;
        Assert.AreEqual(0, first.SubscriberCount);
        Assert.AreEqual(1, current.SubscriberCount);
        Assert.AreSame(binding, portable.XOP.Attributes().OfType<XBoundAttribute>()
            .Single(attribute => ReferenceEquals(attribute.Tag, current)));
        received.Clear();
        first.Publish("Stale");
        Assert.IsEmpty(received);

        int echoes = 0;
        void localEcho(object? sender, PropertyChangedEventArgs e)
        {
            if (e is PlatformPropertyChangedEventArgs && e.PropertyName == "Loop")
            {
                echoes++;
                current.Publish("Loop");
            }
        }
        portable.PropertyChanged += localEcho;
        try
        {
            current.Publish("Loop");
        }
        finally
        {
            portable.PropertyChanged -= localEcho;
        }
        Assert.AreEqual(1, echoes);
        current.Publish("After");
        portable.PublishPortable("Owned");

        string actual = new XElement("notifications", received.Select(pair =>
            new XElement(pair.Args is PlatformPropertyChangedEventArgs ? "platform" : "portable",
                new XAttribute("property", pair.Args.PropertyName!),
                new XAttribute("sender", ReferenceEquals(pair.Sender, current) ? "current" :
                    ReferenceEquals(pair.Sender, portable) ? "portable" : "other")))).ToString();
        string expected = @"
<notifications>
  <platform property=""Loop"" sender=""current"" />
  <platform property=""After"" sender=""current"" />
  <portable property=""Owned"" sender=""portable"" />
</notifications>";
        Assert.AreEqual(XElement.Parse(expected).ToString(), actual);
        Assert.IsInstanceOfType<PortablePropertyChangedEventArgs>(received[2].Args);

        var beforeRejection = portable.XOP.ToString();
        var foreign = new Nemesis_ManualPlatform(new Nemesis_HeadlessImpl());
        Assert.ThrowsExactly<InvalidOperationException>(() => portable.PlatformContext = foreign);
        Assert.ThrowsExactly<InvalidOperationException>(() => portable.PlatformContext = null);
        Assert.AreSame(current, portable.PlatformContext);
        Assert.AreSame(current, binding.Tag);
        Assert.AreEqual(beforeRejection, portable.XOP.ToString());
        Assert.AreEqual(1, current.SubscriberCount);
        Assert.AreEqual(0, foreign.SubscriberCount);
    }

    [TestMethod]
    public void CreationEventOverloadsRetainArgumentsSenderAndHandledState()
    {
        var portable = new Nemesis_HeadlessImpl();
        IOnePagePortableContext contract = portable;
        var sender = new object();
        var received = new List<(object? Sender, EventArgs Args)>();
        portable.CreateComponent += (source, e) => received.Add((source, e));
        var inferred = new CreateComponentEventArgs(NemesisIdentity.Home);
        var inferredHandled = new CreateComponentEventArgs(NemesisIdentity.Other);
        var explicitName = new EventArgs();
        var explicitHandled = new EventArgs();

        Assert.AreSame(inferred, contract.RaiseEvent(sender, inferred));
        Assert.AreSame(inferredHandled, contract.RaiseEvent(sender, inferredHandled, out bool handled));
        Assert.IsTrue(handled);
        Assert.AreSame(explicitName, contract.RaiseEvent(sender, explicitName, MappableEventType.CreateComponent));
        Assert.AreSame(explicitHandled, contract.RaiseEvent(sender, explicitHandled, MappableEventType.CreateComponent, out handled));
        Assert.IsTrue(handled);
        var unknown = new EventArgs();
        Assert.AreSame(unknown, contract.RaiseEvent(sender, unknown, out handled));
        Assert.IsFalse(handled);

        Assert.HasCount(4, received);
        CollectionAssert.AreEqual(new EventArgs[] { inferred, inferredHandled, explicitName, explicitHandled },
            received.Select(pair => pair.Args).ToArray());
        Assert.IsTrue(received.All(pair => ReferenceEquals(pair.Sender, sender)));
        Assert.AreEqual(NemesisIdentity.Home, inferred.OnePageId);
        Assert.AreEqual(NemesisIdentity.Other, inferredHandled.OnePageId);
    }
}
