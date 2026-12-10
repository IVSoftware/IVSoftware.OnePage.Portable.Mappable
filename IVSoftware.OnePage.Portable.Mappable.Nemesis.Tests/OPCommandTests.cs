using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Verifies portable command subscription lifetimes and standard event delivery semantics.
/// </summary>
[TestClass]
public sealed class OPCommandTests
{
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Subscription_SurvivesCollectionWithoutRetainingDelegateSeparately(bool typed)
    {
        var command = CreateCommand(typed);
        var subscriber = new Subscriber();
        Subscribe(command, subscriber);

        // The helper has returned, so its temporary delegate cannot remain a stack root.
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        Raise(command);

        Assert.AreEqual(1, subscriber.Calls);
        Assert.AreSame(command, subscriber.Sender);
        Assert.AreSame(EventArgs.Empty, subscriber.Args);
        GC.KeepAlive(subscriber);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Handler_CanUnsubscribeItselfDuringDelivery(bool typed)
    {
        var command = CreateCommand(typed);
        var trace = new List<string>();
        EventHandler self = null!;
        self = (_, _) =>
        {
            trace.Add("self");
            command.CanExecuteChanged -= self;
        };
        command.CanExecuteChanged += self;
        command.CanExecuteChanged += (_, _) => trace.Add("other");

        Raise(command);
        Raise(command);

        CollectionAssert.AreEqual(new[] { "self", "other", "other" }, trace);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void SubscriptionChanges_AffectNextRaiseAndPreserveCurrentSnapshot(bool typed)
    {
        var command = CreateCommand(typed);
        var trace = new List<string>();
        EventHandler other = (_, _) => trace.Add("other");
        EventHandler added = (_, _) => trace.Add("added");
        bool changed = false;
        command.CanExecuteChanged += (_, _) =>
        {
            trace.Add("first");
            if (!changed)
            {
                changed = true;
                command.CanExecuteChanged -= other;
                command.CanExecuteChanged += added;
            }
        };
        command.CanExecuteChanged += other;

        Raise(command);
        Raise(command);

        CollectionAssert.AreEqual(new[] { "first", "other", "first", "added" }, trace);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void Unsubscription_RemovesOnlyLastMatchingDuplicate(bool typed)
    {
        var command = CreateCommand(typed);
        var trace = new List<string>();
        EventHandler repeated = (_, _) => trace.Add("repeated");
        command.CanExecuteChanged += repeated;
        command.CanExecuteChanged += (_, _) => trace.Add("middle");
        command.CanExecuteChanged += repeated;

        command.CanExecuteChanged -= repeated;
        Raise(command);

        CollectionAssert.AreEqual(new[] { "repeated", "middle" }, trace);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void MulticastUnsubscription_RemovesOnlyLastMatchingSequence(bool typed)
    {
        var command = CreateCommand(typed);
        var trace = new List<string>();
        EventHandler first = (_, _) => trace.Add("first");
        EventHandler second = (_, _) => trace.Add("second");
        EventHandler combined = first + second;
        command.CanExecuteChanged += combined;
        command.CanExecuteChanged += combined;

        command.CanExecuteChanged -= combined;
        Raise(command);

        CollectionAssert.AreEqual(new[] { "first", "second" }, trace);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void NullAndUnmatchedUnsubscriptions_AreHarmless(bool typed)
    {
        var command = CreateCommand(typed);
        int calls = 0;
        EventHandler retained = (_, _) => calls++;
        command.CanExecuteChanged += retained;
        command.CanExecuteChanged += null;
        command.CanExecuteChanged -= null;
        command.CanExecuteChanged -= (_, _) => Assert.Fail("Not subscribed");
        Raise(command);
        command.CanExecuteChanged -= retained;
        Raise(command);

        Assert.AreEqual(1, calls);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ReentrantRaise_UsesUpdatedSubscriptions(bool typed)
    {
        var command = CreateCommand(typed);
        var trace = new List<string>();
        EventHandler self = null!;
        self = (_, _) =>
        {
            trace.Add("self");
            command.CanExecuteChanged -= self;
            Raise(command);
        };
        command.CanExecuteChanged += self;
        command.CanExecuteChanged += (_, _) => trace.Add("other");

        Raise(command);

        CollectionAssert.AreEqual(new[] { "self", "other", "other" }, trace);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ConcurrentSubscriptionChanges_PreserveEveryAdditionAndRemoval(bool typed)
    {
        var command = CreateCommand(typed);
        int calls = 0;
        var handlers = Enumerable.Range(0, 128)
            .Select(_ => new EventHandler((_, _) => Interlocked.Increment(ref calls)))
            .ToArray();

        Parallel.ForEach(handlers, handler => command.CanExecuteChanged += handler);
        Raise(command);
        Assert.AreEqual(handlers.Length, calls);

        calls = 0;
        Parallel.ForEach(handlers, handler => command.CanExecuteChanged -= handler);
        Raise(command);
        Assert.AreEqual(0, calls);
    }

    private static ICommand CreateCommand(bool typed) => typed
        ? new OPCommand<int>(_ => { })
        : new OPCommand(_ => { });

    private static void Raise(ICommand command)
    {
        if (command is OPCommand untyped)
            untyped.ChangeCanExecute();
        else
            ((OPCommand<int>)command).ChangeCanExecute();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Subscribe(ICommand command, Subscriber subscriber)
    {
        command.CanExecuteChanged += subscriber.OnChanged;
    }

    private sealed class Subscriber
    {
        public int Calls { get; private set; }
        public object? Sender { get; private set; }
        public EventArgs? Args { get; private set; }

        public void OnChanged(object? sender, EventArgs e)
        {
            Calls++;
            Sender = sender;
            Args = e;
        }
    }
}
