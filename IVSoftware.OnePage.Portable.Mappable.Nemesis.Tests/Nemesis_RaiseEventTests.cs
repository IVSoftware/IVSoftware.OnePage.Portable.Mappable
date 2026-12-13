using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable;

[assembly: DoNotParallelize]

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Verifies exact-type dispatch, notification order, and argument identity.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
[TestClass]
public sealed class Nemesis_RaiseEventTests
{
    [TestMethod]
    public void RaiseEvent_RunsFirstExactHandlerBeforeBroadcast()
    {
        var explicitSender = new IVSoftware.OnePage.Portable.Mappable.Events.FrameworkEventSender(
            new object(), IVSoftware.OnePage.Portable.Mappable.Events.FrameworkEvent.PropertyChanged);
        var request = new Request();
        var derivedRequest = new DerivedRequest();
        var observed = new List<(object? Sender, EventArgs Args)>();

        Framework.FrameworkEventRaised += Observe;
        try
        {
            Framework.RegisterEventHandler(
                (typeof(Request), static (sender, args) =>
                {
                    var matched = (Request)args;
                    matched.DedicatedSender = sender;
                    matched.Handled = true;
                    matched.Trace.Add("first dedicated handler");
                }));
            Framework.RegisterEventHandler(
                (typeof(Request), static (_, args) => ((Request)args).Trace.Add("second dedicated handler")));

            var returned = Framework.RaiseEvent<EventArgs>(explicitSender, request);
            var returnedDerived = Framework.RaiseEvent(null, derivedRequest);

            CollectionAssert.AreEqual(
                new[] { "first dedicated handler", "broadcast with handled result" },
                request.Trace);
            CollectionAssert.AreEqual(new[] { "broadcast without handled result" }, derivedRequest.Trace);
            Assert.HasCount(2, observed);
            Assert.AreSame(explicitSender, request.DedicatedSender);
            Assert.AreSame(explicitSender, observed[0].Sender);
            Assert.AreSame(request, observed[0].Args);
            Assert.AreSame(request, returned);
            Assert.IsNull(observed[1].Sender, "The current envelope API preserves an explicitly absent sender.");
            Assert.AreSame(derivedRequest, observed[1].Args);
            Assert.AreSame(derivedRequest, returnedDerived);
        }
        finally
        {
            Framework.FrameworkEventRaised -= Observe;
        }

        void Observe(object? sender, EventArgs args)
        {
            if (args is Request current)
            {
                observed.Add((sender, args));
                current.Trace.Add(current.Handled ? "broadcast with handled result" : "broadcast without handled result");
            }
        }
    }

    private class Request : EventArgs
    {
        public List<string> Trace { get; } = [];
        public object? DedicatedSender { get; set; }
        public bool Handled { get; set; }
    }

    private sealed class DerivedRequest : Request
    {
    }
}
