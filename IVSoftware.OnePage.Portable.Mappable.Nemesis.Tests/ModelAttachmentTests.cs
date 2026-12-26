using IVSoftware.OnePage.Portable.Mappable.Events;
using System.ComponentModel;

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

}
