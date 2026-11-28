using System.Collections.Concurrent;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.StdImpl;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Verifies dispatch through the maintained clickable and XOP-bound sinks.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - Local model nodes keep routing independent of the application model.
/// </remarks>
[TestClass]
public sealed class Nemesis_ClickableRoutingTests
{
    private static readonly TimeSpan WaitLimit = TimeSpan.FromSeconds(5);

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public async Task ClickAwaitsItsAncestorAndContinuesOnlyWhenUnhandled(bool handleAtParent)
    {
        var clickable = new OnePageClickableImpl();
        IOnePageClickable source = clickable;
        var trace = new ConcurrentQueue<string>();
        var input = new ClickableEventArgs(new EventArgs(), ClickableEventType.Clicked);
        var entered = new TaskCompletionSource<(object Source, ClickableEventArgs Args)>(
            TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var selfSink = new OnePageClickableSinkImpl();
        var parentSink = new Nemesis_AwaitingClickableSink(async (sender, e) =>
        {
            e.Handled = handleAtParent;
            entered.SetResult((sender, e));
            await release.Task;
            trace.Enqueue("parent completed");
        });
        var rootSink = new OnePageClickableSinkImpl();
        var parent = new XElement("parent");
        var root = new XElement("root", parent);
        clickable.XOP.WithBoundOPID(clickable.OnePageId);
        clickable.PXOP = parent;
        clickable.XOP.SetBoundAttributeValue(selfSink, "sink");
        parent.SetBoundAttributeValue(parentSink, "sink");
        root.SetBoundAttributeValue(rootSink, "sink");

        source.Clicked += (sender, e) =>
        {
            Assert.AreSame(source, sender);
            Assert.AreSame(input, e);
            trace.Enqueue("clicked");
        };
        Observe(selfSink, "self");
        Observe(parentSink, "parent");
        Observe(rootSink, "root");

        Task dispatch = source.PerformClickableEvent(new object(), input);
        try
        {
            var call = await entered.Task.WaitAsync(WaitLimit);
            Assert.AreSame(source, call.Source);
            Assert.AreSame(input, call.Args);
            Assert.AreEqual(handleAtParent, input.Handled);
            Assert.IsFalse(dispatch.IsCompleted, "The parent's work is still pending, even when it handles the click.");
            Assert.AreEqual("clicked > self > parent", string.Join(" > ", trace));
        }
        finally
        {
            release.TrySetResult();
            await dispatch.WaitAsync(WaitLimit);
        }

        string actual = string.Join(" > ", trace);
        string expected = handleAtParent
            ? "clicked > self > parent > parent completed"
            : "clicked > self > parent > parent completed > root";
        Assert.AreEqual(expected, actual);
        Assert.HasCount(handleAtParent ? 2 : 3, input.Visited);

        void Observe(OnePageClickableSinkImpl sink, string name)
        {
            sink.DescendantClickableEvent += (sender, e) =>
            {
                Assert.AreSame(sink, sender);
                Assert.AreSame(input, e);
                Assert.Contains<IOnePageClickableSink>(sink, e.Visited);
                trace.Enqueue(name);
            };
        }
    }

    [TestMethod]
    public async Task RepeatedSinkBindingReportsReentryAndRelaysOnlyOnce()
    {
        var clickable = new OnePageClickableImpl();
        var input = new ClickableEventArgs(ClickableEventType.Clicked);
        var sink = new OnePageClickableSinkImpl();
        var parent = new XElement("parent");
        clickable.XOP.WithBoundOPID(clickable.OnePageId);
        clickable.PXOP = parent;
        clickable.XOP.SetBoundAttributeValue(sink, "sink");
        parent.SetBoundAttributeValue(sink, "sink");
        var trace = new List<string>();
        sink.DescendantClickableEvent += (sender, e) =>
        {
            Assert.AreSame(sink, sender);
            Assert.AreSame(input, e);
            trace.Add("relayed");
        };

        using var observation = sink.WithOnDispose(
            onInit: (_, _) => Throw.BeginThrowOrAdvise += ObserveReentry,
            onDispose: (_, _) => Throw.BeginThrowOrAdvise -= ObserveReentry);
        await clickable.PerformClickableEvent(clickable, input).WaitAsync(WaitLimit);

        Assert.AreEqual("relayed > reentry", string.Join(" > ", trace));
        Assert.AreSame(sink, input.Visited.Single());

        void ObserveReentry(object? sender, Throw e)
        {
            if (ReferenceEquals(sender, sink) &&
                e.Exception is InvalidOperationException { Message: "CRITICAL FAULT: Unexpected Reentry" })
            {
                trace.Add("reentry");
                e.Handled = true;
            }
        }
    }

    /// <summary>
    /// Holds the work owned by a sink after the maintained relay records its visit.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    private sealed class Nemesis_AwaitingClickableSink(Func<object, ClickableEventArgs, Task> work)
        : OnePageClickableSinkImpl
    {
        public override async Task SinkClickableEvent(object sender, ClickableEventArgs e)
        {
            await base.SinkClickableEvent(sender, e);
            await work(sender, e);
        }
    }
}
