using IVSoftware.OnePage.Portable.Mappable.Events;
using System.ComponentModel;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

[TestClass]
public sealed class ModelAttachmentTests
{
    private enum EventId { First, Second }

    [TestMethod]
    public void EnumIdentityDistinguishesEventsWithIdenticalArgumentTypes()
    {
        var trace = new List<string>();
        void Observe(object? sender, EventArgs args)
        {
            if (sender is FrameworkEventSender { EventId: EventId.First }) trace.Add("first");
            if (sender is FrameworkEventSender { EventId: EventId.Second }) trace.Add("second");
        }
        Framework.FrameworkEventRaised += Observe;
        try
        {
            Framework.RaiseEvent(new FrameworkEventSender(this, EventId.Second), new CancelEventArgs());
            Framework.RaiseEvent(new FrameworkEventSender(this, EventId.First), new CancelEventArgs());
        }
        finally { Framework.FrameworkEventRaised -= Observe; }
        CollectionAssert.AreEqual(new[] { "second", "first" }, trace);
    }

    [TestMethod]
    public void CancellationUsesIdentifiedStaticEventAndCanBeRetried()
    {
        var component = new Component();
        var parent = new XElement("parent");
        var calls = 0;
        BeforeAttachToModelEventArgs? observed = null;
        Framework.BeforeAttachToModel += Cancel;
        Framework.FrameworkEventRaised += Broadcast;
        try
        {
            Assert.IsFalse(Framework.TryAttachToModel(component, parent));
            Assert.IsNull(component.XOP.Parent);
            Assert.AreEqual(1, calls);
        }
        finally
        {
            Framework.BeforeAttachToModel -= Cancel;
            Framework.FrameworkEventRaised -= Broadcast;
        }
        Assert.IsTrue(Framework.TryAttachToModel(component, parent));
        Assert.AreSame(parent, component.XOP.Parent);
        Assert.IsTrue(Framework.TryAttachToModel(component, parent));
        Assert.IsFalse(Framework.TryAttachToModel(component, new XElement("other")));
        Assert.AreSame(parent, component.XOP.Parent);

        void Cancel(object? sender, CancelEventArgs args)
        {
            var envelope = (FrameworkEventSender)sender!;
            Assert.AreEqual(StdFrameworkEventId.BeforeAttachToModel, envelope.EventId);
            Assert.AreSame(component, envelope.Sender);
            observed = (BeforeAttachToModelEventArgs)args;
            Assert.AreSame(parent, observed.Parent);
            Assert.AreSame(component, observed.Component);
            Assert.IsNull(component.XOP.Parent);
            args.Cancel = true;
            calls++;
        }
        void Broadcast(object? sender, EventArgs args)
        {
            if (sender is not FrameworkEventSender { EventId: StdFrameworkEventId.BeforeAttachToModel }) return;
            Assert.AreSame(observed, args);
            Assert.IsTrue(((CancelEventArgs)args).Cancel);
        }
    }

    [TestMethod]
    public void PreviewPayloadDoesNotSelectPreviewEventUnderAnotherIdentity()
    {
        var called = false;
        Framework.PreviewType += Observe;
        try
        {
            var payload = new PreviewTypeEventArgs((Enum)EventId.First);
            Framework.RaiseEvent(new FrameworkEventSender(this, StdFrameworkEventId.PropertyChanged), payload);
            Assert.IsFalse(called);
        }
        finally { Framework.PreviewType -= Observe; }
        void Observe(object? sender, PreviewTypeEventArgs args) => called = true;
    }

    private sealed class Component : OPMappableImpl { }
}
