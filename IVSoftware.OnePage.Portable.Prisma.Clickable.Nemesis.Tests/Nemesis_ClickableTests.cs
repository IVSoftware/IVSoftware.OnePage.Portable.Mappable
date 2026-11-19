using System.Threading.Channels;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Laterals;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Clickable.Nemesis.Tests;

/// <summary>
/// Nemesis-generated verification of local hold retirement and preserved clickable delivery.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - Real watchdog deadlines post into a controlled dispatcher; tests choose when delivery runs.
/// - The fixture proves portable behavior and model identity, not native rendering or device input.
/// </remarks>
[TestClass]
[DoNotParallelize]
public sealed class Nemesis_ClickableTests
{
    private static readonly TimeSpan Deadline = TimeSpan.FromSeconds(5);

    private enum Actions { Search, Forward }

    /// <summary>
    /// Expiration consumes one logical hold while release and the following click retain recognition.
    /// </summary>
    [TestMethod]
    public async Task ExpiredHoldPreservesReleaseAndLongPressClickTrace()
    {
        var dispatcher = new PostedInput();
        var clickable = CreateClickable(dispatcher.Dispatch);
        var source = new object();
        var nativePress = new EventArgs();
        var trace = new List<string>();
        var delivered = new List<OnePageClickableEventArgs>();
        clickable.ClickableEventHandler = input =>
        {
            delivered.Add(input);
            trace.Add(Snapshot(clickable, input));
            Assert.AreSame(source, input.OriginalSender);
            Assert.AreEqual(Actions.Search, input.OPID);
            if (input.EventType == OnePageClickableEventType.LongPressed)
            {
                Assert.IsFalse(clickable.IsPressed, "The deadline must retire the logical press before application work runs.");
                Assert.AreSame(nativePress, input.NativeEventArgs);
            }
        };

        try
        {
            await clickable.PerformClickableEventAsync(source, nativePress, OnePageClickableEventType.Pressed);
            var expired = await dispatcher.TakeAsync();
            expired();
            Assert.IsFalse(clickable.IsPressed);
            Assert.IsTrue(clickable.IsLongPressDetected);

            await clickable.PerformClickableEventAsync(source, EventArgs.Empty, OnePageClickableEventType.Released);
            await clickable.PerformClickableEventAsync(source, EventArgs.Empty, OnePageClickableEventType.Clicked);
            await clickable.PerformClickableEventAsync(source, EventArgs.Empty, OnePageClickableEventType.Clicked);

            CollectionAssert.AreEqual(new[]
            {
                "Pressed: pressed=True, recognized=False, inputLong=False",
                "LongPressed: pressed=False, recognized=True, inputLong=True",
                "Released: pressed=False, recognized=True, inputLong=True",
                "Clicked: pressed=False, recognized=False, inputLong=True",
                "Clicked: pressed=False, recognized=False, inputLong=False",
            }, trace);
            Assert.AreEqual(1, delivered.Count(input => input.EventType == OnePageClickableEventType.LongPressed));
            Assert.IsTrue(delivered.All(input => input.Outcome == OnePageClickableCompletion.Completed));
            Assert.IsNull(clickable.LastError);
        }
        finally { clickable.CancelInput(); }
    }

    /// <summary>
    /// A release processed before the queued recognition callback prevents a stale long press.
    /// </summary>
    [TestMethod]
    public async Task ReleaseBeforeQueuedRecognitionLeavesAnOrdinaryClick()
    {
        var dispatcher = new PostedInput();
        var clickable = CreateClickable(dispatcher.Dispatch);
        var trace = new List<string>();
        clickable.ClickableEventHandler = input => trace.Add(Snapshot(clickable, input));
        try
        {
            await clickable.PerformClickableEventAsync(this, EventArgs.Empty, OnePageClickableEventType.Pressed);
            var queuedDeadline = await dispatcher.TakeAsync();
            await clickable.PerformClickableEventAsync(this, EventArgs.Empty, OnePageClickableEventType.Released);
            queuedDeadline();
            await clickable.PerformClickableEventAsync(this, EventArgs.Empty, OnePageClickableEventType.Clicked);

            CollectionAssert.AreEqual(new[]
            {
                "Pressed: pressed=True, recognized=False, inputLong=False",
                "Released: pressed=False, recognized=False, inputLong=False",
                "Clicked: pressed=False, recognized=False, inputLong=False",
            }, trace);
            Assert.IsFalse(clickable.IsPressed);
            Assert.IsFalse(clickable.IsLongPressDetected);
        }
        finally { clickable.CancelInput(); }
    }

    /// <summary>
    /// A new press works after a consumed hold even when its native release never arrived.
    /// </summary>
    [TestMethod]
    public async Task MissingReleaseDoesNotStrandTheNextPress()
    {
        var dispatcher = new PostedInput();
        var clickable = CreateClickable(dispatcher.Dispatch);
        var trace = new List<string>();
        clickable.ClickableEventHandler = input => trace.Add(Snapshot(clickable, input));
        try
        {
            await clickable.PerformClickableEventAsync(this, EventArgs.Empty, OnePageClickableEventType.Pressed);
            (await dispatcher.TakeAsync())();
            Assert.IsFalse(clickable.IsPressed);

            await clickable.PerformClickableEventAsync(this, EventArgs.Empty, OnePageClickableEventType.Pressed);
            Assert.IsTrue(clickable.IsPressed, "A stale press gate must not reject the next native press.");
            Assert.IsFalse(clickable.IsLongPressDetected, "The new gesture must not inherit the previous recognition.");
            await clickable.PerformClickableEventAsync(this, EventArgs.Empty, OnePageClickableEventType.Released);
            await clickable.PerformClickableEventAsync(this, EventArgs.Empty, OnePageClickableEventType.Clicked);

            CollectionAssert.AreEqual(new[]
            {
                "Pressed: pressed=True, recognized=False, inputLong=False",
                "LongPressed: pressed=False, recognized=True, inputLong=True",
                "Pressed: pressed=True, recognized=False, inputLong=False",
                "Released: pressed=False, recognized=False, inputLong=False",
                "Clicked: pressed=False, recognized=False, inputLong=False",
            }, trace);
        }
        finally { clickable.CancelInput(); }
    }

    /// <summary>
    /// An unavailable deadline retires the hold without completing already deferred input work.
    /// </summary>
    [TestMethod]
    public async Task UnavailableDeadlinePreservesAdmittedDeferredDelivery()
    {
        var dispatcher = new PostedInput();
        var clickable = CreateClickable(dispatcher.Dispatch);
        var available = true;
        var releaseWork = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        OnePageClickableEventArgs? accepted = null;
        Task? execution = null;
        var longPresses = 0;
        clickable.InputEligibility = () => available;
        clickable.ClickableEventHandler = input =>
        {
            if (input.EventType == OnePageClickableEventType.LongPressed) longPresses++;
            if (input.EventType != OnePageClickableEventType.Pressed) return;
            accepted = input;
            input.Defer();
            input.Handled = true;
            execution = CompleteWorkAsync(input, releaseWork.Task);
        };

        try
        {
            var delivery = clickable.PerformClickableEventAsync(this, EventArgs.Empty, OnePageClickableEventType.Pressed);
            Assert.IsNotNull(accepted);
            Assert.IsNotNull(execution);
            var expired = await dispatcher.TakeAsync();
            available = false;
            expired();

            Assert.IsFalse(clickable.IsPressed);
            Assert.IsFalse(clickable.IsLongPressDetected);
            Assert.AreEqual(0, longPresses);
            Assert.AreEqual(OnePageClickableCompletion.Pending, accepted.Outcome,
                "Gesture retirement must not supersede the accepted event's completion owner.");
            Assert.IsFalse(delivery.IsCompleted);
            Assert.IsFalse(execution.IsCompleted);
            Assert.IsTrue(accepted.Handled);

            releaseWork.SetResult();
            await execution.WaitAsync(Deadline);
            await delivery.WaitAsync(Deadline);
            Assert.AreEqual(OnePageClickableCompletion.Completed, accepted.Outcome);
            Assert.IsNull(clickable.LastError);
        }
        finally
        {
            releaseWork.TrySetResult();
            accepted?.Complete();
            clickable.CancelInput();
        }
    }

    /// <summary>
    /// Forwarded activation preserves source identity, monotonic handling and owned completion.
    /// </summary>
    [TestMethod]
    public async Task ForwardedActivationPreservesIdentityAndHandling()
    {
        var origin = CreateClickable(action => action());
        var lateral = new OPClickableImpl(action => action()) { OPID = Actions.Forward };
        var originalSource = new object();
        var forwardingSource = new object();
        var native = new EventArgs();
        OnePageClickableEventArgs? outer = null;
        OnePageClickableEventArgs? inner = null;
        Task? forwarding = null;
        lateral.ClickableEventHandler = input =>
        {
            inner = input;
            input.Handled = true;
            input.Handled = false;
        };
        origin.ClickableEventHandler = input =>
        {
            outer = input;
            input.Defer();
            forwarding = ForwardAsync(input);
        };

        await origin.PerformClickableEventAsync(originalSource, native, OnePageClickableEventType.Clicked);
        Assert.IsNotNull(forwarding);
        await forwarding.WaitAsync(Deadline);
        Assert.IsNotNull(outer);
        Assert.IsNotNull(inner);
        Assert.AreSame(originalSource, outer.Sender);
        Assert.AreSame(originalSource, inner.OriginalSender);
        Assert.AreSame(forwardingSource, inner.Sender);
        Assert.AreSame(native, outer.NativeEventArgs);
        Assert.AreSame(outer, inner.NativeEventArgs);
        Assert.AreEqual(Actions.Search, outer.OPID);
        Assert.AreEqual(Actions.Forward, inner.OPID);
        Assert.IsTrue(outer.Handled);
        Assert.IsTrue(inner.Handled);
        Assert.IsFalse(outer.TryVisit(originalSource), "The origin must not be admitted twice into its forwarding history.");
        Assert.IsTrue(outer.TryVisit(forwardingSource));
        Assert.IsFalse(outer.TryVisit(forwardingSource));
        Assert.AreEqual(OnePageClickableCompletion.Completed, outer.Outcome);
        Assert.AreEqual(OnePageClickableCompletion.Completed, inner.Outcome);

        async Task ForwardAsync(OnePageClickableEventArgs input)
        {
            await lateral.PerformClickableEventAsync(forwardingSource, input, OnePageClickableEventType.Clicked);
            input.Complete();
        }
    }

    /// <summary>
    /// Admission retains the clickable's identity and original canonical node in an isolated model.
    /// </summary>
    [TestMethod]
    public void PortableAdmissionPreservesTheClickableOwnerAndNode()
    {
        Assert.AreSame(typeof(OnePageMappableImpl).Assembly, typeof(OPClickableImpl).Assembly,
            "The portable NuGet owns clickable behavior alongside the canonical mappable implementation.");
        Assert.AreEqual(typeof(OnePageMappableImpl), typeof(OPClickableImpl).BaseType,
            "Clickable identity must derive directly from the canon without a Components compatibility base.");
        var clickable = CreateClickable(action => action());
        var node = clickable.XOP;
        var model = new XElement("model");
        clickable.PXOP = model;

        Assert.AreSame(node, clickable.XOP);
        Assert.AreSame(model, node.Parent);
        Assert.AreSame(node, model.Elements().Single());
        Assert.AreSame(clickable, node.To<IOnePageClickable>());
        Assert.AreSame(clickable, ((IOnePageMappable)clickable).PortableContext);
        Assert.AreEqual(Actions.Search, node.To<Enum>());
        Assert.IsNull(clickable.PlatformContext, "This portable fixture must not pretend to prove native realization.");
    }

    private static OPClickableImpl CreateClickable(Action<Action> dispatch) => new(dispatch)
    {
        OPID = Actions.Search,
        LongPressedDelay = TimeSpan.FromMilliseconds(120),
    };

    private static string Snapshot(OPClickableImpl clickable, OnePageClickableEventArgs input) =>
        $"{input.EventType}: pressed={clickable.IsPressed}, recognized={clickable.IsLongPressDetected}, inputLong={input.IsLongPress}";

    private static async Task CompleteWorkAsync(OnePageClickableEventArgs input, Task release)
    {
        await release;
        input.Complete();
    }

    /// <summary>
    /// Nemesis-generated dispatcher fixture exposes real deadline posts without guessing quiet intervals.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; local support for the clickable peer verification.
    /// </remarks>
    private sealed class PostedInput
    {
        private readonly Channel<Action> posted = Channel.CreateUnbounded<Action>();

        public void Dispatch(Action action) => posted.Writer.TryWrite(action);

        public Task<Action> TakeAsync() => posted.Reader.ReadAsync().AsTask().WaitAsync(Deadline);
    }
}
