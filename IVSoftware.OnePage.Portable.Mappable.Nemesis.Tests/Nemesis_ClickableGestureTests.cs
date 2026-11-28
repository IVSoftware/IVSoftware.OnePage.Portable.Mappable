using System.Diagnostics;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.StdImpl;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Verifies the maintained clickable's gesture events and long-press settlement.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - Timed cases observe the real watchdog through its events and awaitable epoch.
/// </remarks>
[TestClass]
public sealed class Nemesis_ClickableGestureTests
{
    private static readonly TimeSpan SettlementTimeout = TimeSpan.FromSeconds(5);

    [TestMethod]
    public async Task HeadlessGesturesRaiseTheMatchingEventsWithTheirOriginalArguments()
    {
        var clickable = new OnePageClickableImpl { LongPressDelay = SettlementTimeout };
        IOnePageClickable source = clickable;
        Assert.IsNull(clickable.PlatformContext);
        Assert.IsNull(clickable.XOP.Parent);
        var nativeSender = new object();
        var nativeArgs = new EventArgs();
        ClickableEventArgs[] input =
        [
            new(nativeArgs, ClickableEventType.Pressed),
            new(nativeArgs, ClickableEventType.Clicked),
            new(nativeArgs, ClickableEventType.LongPressed),
            new(nativeArgs, ClickableEventType.Released),
        ];
        var observed = new List<(string Event, object? Sender, EventArgs Args)>();
        source.Pressed += (sender, e) => observed.Add((nameof(source.Pressed), sender, e));
        source.Clicked += (sender, e) => observed.Add((nameof(source.Clicked), sender, e));
        source.LongPressed += (sender, e) => observed.Add((nameof(source.LongPressed), sender, e));
        source.Released += (sender, e) => observed.Add((nameof(source.Released), sender, e));

        try
        {
            foreach (var args in input)
                await source.PerformClickableEvent(nativeSender, args);

            const string expected = """
                Pressed
                Clicked
                LongPressed
                Released
                """;
            Assert.AreEqual(expected.ReplaceLineEndings("\n"), string.Join("\n", observed.Select(entry => entry.Event)));
            for (var index = 0; index < observed.Count; index++)
            {
                Assert.AreSame(clickable, observed[index].Sender);
                Assert.AreSame(input[index], observed[index].Args);
                Assert.AreSame(nativeArgs, input[index].NativeEventArgs);
            }
        }
        finally
        {
            clickable.WDTLongPress.Cancel();
        }
    }

    [TestMethod]
    public async Task RepeatedPressRestartsTheWatchdogAndRaisesOneLongPress()
    {
        var clickable = new OnePageClickableImpl();
        var watchdog = clickable.WDTLongPress;
        Assert.AreEqual(TimeSpan.FromMilliseconds(400), clickable.LongPressDelay);
        Assert.AreEqual(clickable.LongPressDelay, watchdog.Interval);
        var longPressed = new TaskCompletionSource<(object? Sender, EventArgs Args, long Timestamp)>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var longPressCount = 0;
        clickable.LongPressed += (sender, e) =>
        {
            Interlocked.Increment(ref longPressCount);
            longPressed.TrySetResult((sender, e, Stopwatch.GetTimestamp()));
        };

        try
        {
            // Give both synthetic presses ample time to execute before the first deadline.
            clickable.LongPressDelay = TimeSpan.FromMilliseconds(600);
            await clickable.PerformClickableEvent(this, new ClickableEventArgs(ClickableEventType.Pressed));
            Assert.IsTrue(watchdog.Running);
            var settlement = AwaitLongPressEpochAsync(clickable);

            // The earlier, shorter deadline must not publish after the second press.
            var restartedDelay = TimeSpan.FromMilliseconds(1300);
            clickable.LongPressDelay = restartedDelay;
            Assert.AreEqual(restartedDelay, watchdog.Interval);
            var restartedAt = Stopwatch.GetTimestamp();
            await clickable.PerformClickableEvent(this, new ClickableEventArgs(ClickableEventType.Pressed));

            var observed = await longPressed.Task.WaitAsync(SettlementTimeout);
            await settlement.WaitAsync(SettlementTimeout);
            var elapsed = Stopwatch.GetElapsedTime(restartedAt, observed.Timestamp);
            Assert.IsTrue(elapsed >= restartedDelay - TimeSpan.FromMilliseconds(80),
                $"Long press arrived {elapsed.TotalMilliseconds:F0} ms after restart.");
            Assert.AreSame(clickable, observed.Sender);
            Assert.IsInstanceOfType<ClickableEventArgs>(observed.Args);
            Assert.AreEqual(ClickableEventType.LongPressed, ((ClickableEventArgs)observed.Args).EventType);
            Assert.AreEqual(1, Volatile.Read(ref longPressCount));
        }
        finally
        {
            watchdog.Cancel();
        }
    }

    [TestMethod]
    public async Task ReleaseCancelsAnArmedWatchdogWithoutPublishingLongPress()
    {
        var clickable = new OnePageClickableImpl { LongPressDelay = TimeSpan.FromSeconds(1) };
        var watchdog = clickable.WDTLongPress;
        var cancelled = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var longPressCount = 0;
        watchdog.Cancelled += (_, _) => cancelled.TrySetResult();
        clickable.LongPressed += (_, _) => Interlocked.Increment(ref longPressCount);

        try
        {
            await clickable.PerformClickableEvent(this, new ClickableEventArgs(ClickableEventType.Pressed));
            Assert.IsTrue(watchdog.Running);
            var settlement = AwaitLongPressEpochAsync(clickable);

            await clickable.PerformClickableEvent(this, new ClickableEventArgs(ClickableEventType.Released));

            await cancelled.Task.WaitAsync(SettlementTimeout);
            await settlement.WaitAsync(SettlementTimeout);
            Assert.IsFalse(watchdog.Running);
            Assert.AreEqual(0, Volatile.Read(ref longPressCount));
        }
        finally
        {
            watchdog.Cancel();
        }
    }

    private static async Task AwaitLongPressEpochAsync(OnePageClickableImpl clickable)
    {
        await clickable.WDTLongPress;
    }
}
