using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Events;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Nemesis-generated verification that legacy static calls and the framework contract share one owner.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the existing framework event checks.
/// - Observes model identity and dispatch without changing the shared model or resource state.
/// </remarks>
[TestClass, DoNotParallelize]
public sealed class Nemesis_FrameworkInstanceTests
{
    /// <summary>
    /// Supplies arguments without a dedicated framework handler.
    /// </summary>
    private sealed class ContractEventArgs : EventArgs { }

    /// <summary>
    /// Preserves model identity and the same event subscriptions through both framework access paths.
    /// </summary>
    [TestMethod]
    public void StaticFacadeAndContractShareModelAndBroadcastSubscriptions()
    {
        IOnePageFramework instance = Framework.Instance;
        Assert.AreSame(instance, Framework.Instance);
        Assert.AreSame(Framework.Model, instance.Model);
        Assert.AreSame(instance.Model, instance.Model);

        var sender = new FrameworkEventSender(this, FrameworkEvent.PropertyChanged);
        var arguments = new ContractEventArgs();
        var trace = new List<string>();
        EventHandler staticObserver = (actualSender, actualArgs) =>
        {
            Assert.AreSame(sender, actualSender);
            Assert.AreSame(arguments, actualArgs);
            trace.Add("static");
        };
        EventHandler contractObserver = (actualSender, actualArgs) =>
        {
            Assert.AreSame(sender, actualSender);
            Assert.AreSame(arguments, actualArgs);
            trace.Add("contract");
        };

        Framework.FrameworkEventRaised += staticObserver;
        instance.FrameworkEventRaised += contractObserver;
        try
        {
            // Both entry points return the original arguments and reach both subscriptions.
            Assert.AreSame(arguments, Framework.RaiseEvent(sender, arguments));
            Assert.AreSame(arguments, instance.RaiseEvent(sender, arguments));
            CollectionAssert.AreEqual(new[] { "static", "contract", "static", "contract" }, trace);

            // Removing through the other access path reaches the same event backing field.
            instance.FrameworkEventRaised -= staticObserver;
            Framework.FrameworkEventRaised -= contractObserver;
            trace.Clear();
            Framework.RaiseEvent(sender, arguments);
            Assert.AreEqual(0, trace.Count);
        }
        finally
        {
            Framework.FrameworkEventRaised -= staticObserver;
            instance.FrameworkEventRaised -= contractObserver;
        }
    }
}
