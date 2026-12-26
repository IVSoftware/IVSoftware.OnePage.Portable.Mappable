using IVSoftware.OnePage.Portable.Mappable.Events;

[assembly: DoNotParallelize]

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Verifies synchronous broadcast, subscriber interpretation, and envelope identity.
/// </summary>
[TestClass]
public sealed class Nemesis_RaiseEventTests
{
    private enum AppEvent { Changed }

    [TestMethod]
    public void RaiseEvent_BroadcastsUnregisteredIdentityAndPreservesArguments()
    {
        var envelope = new FrameworkEventSender(new object(), AppEvent.Changed);
        var request = new Request();
        var observations = new List<(object? Sender, EventArgs Args)>();
        Framework.FrameworkEventRaised += Interpret;
        Framework.FrameworkEventRaised += Observe;
        try
        {
            Assert.AreSame(request, Framework.RaiseEvent<EventArgs>(envelope, request));
            Assert.IsTrue(request.Interpreted);
            Assert.HasCount(1, observations);
            Assert.AreSame(envelope, observations[0].Sender);
            Assert.AreSame(request, observations[0].Args);

            var unrelated = new Request();
            Assert.AreSame(unrelated, Framework.RaiseEvent(null, unrelated));
            Assert.IsFalse(unrelated.Interpreted);
            Assert.HasCount(2, observations);
            Assert.IsNull(observations[1].Sender);
        }
        finally
        {
            Framework.FrameworkEventRaised -= Interpret;
            Framework.FrameworkEventRaised -= Observe;
        }

        void Interpret(object? sender, EventArgs args)
        {
            if (sender is FrameworkEventSender { EventId: AppEvent.Changed } && args is Request value)
                value.Interpreted = true;
        }
        void Observe(object? sender, EventArgs args) => observations.Add((sender, args));
    }

    private sealed class Request : EventArgs
    {
        public bool Interpreted { get; set; }
    }
}