using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using IVSoftware.OnePage.Portable.Enums;

namespace IVSoftware.OnePage.Portable.Events;

/// <summary>
/// Carries clickable identity, original input, handling state, and an owned deferred completion.
/// </summary>
/// <remarks>
/// Call Defer synchronously in the routing callback before starting asynchronous work.
/// Finish with Complete or Fail. The input owner settles superseded work normally.
/// Handled only moves to true and propagates through wrapped input arguments.
/// </remarks>
public sealed class OnePageClickableEventArgs : EventArgs
{
    /// <summary>
    /// Snapshots one delivery or wraps an existing input without replacing its original source.
    /// </summary>
    public OnePageClickableEventArgs(object sender, EventArgs nativeEventArgs,
        OnePageClickableEventType eventType, Enum? opid, Enum? glyphKey,
        bool isLongPress, Action<Exception> reportFault)
    {
        Sender = sender;
        NativeEventArgs = nativeEventArgs;
        EventType = eventType;
        OPID = opid;
        GlyphKey = glyphKey;
        IsLongPress = isLongPress;
        this.reportFault = reportFault;
        Visited = visited.AsReadOnly();
        TryVisit(sender);
    }

    private readonly object gate = new();
    private readonly TaskCompletionSource<object?> completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly Action<Exception> reportFault;
    private readonly List<object> visited = new();
    private bool handled;
    private bool deferred;
    private bool dispatchOpen = true;
    private OnePageClickableCompletion outcome;

    public object Sender { get; }
    public object OriginalSender => (NativeEventArgs as OnePageClickableEventArgs)?.OriginalSender ?? Sender;
    public EventArgs NativeEventArgs { get; }
    public OnePageClickableEventType EventType { get; }
    public Enum? OPID { get; }
    public Enum? GlyphKey { get; }
    public bool IsLongPress { get; }
    public IReadOnlyList<object> Visited { get; }
    public OnePageClickableCompletion Outcome { get { lock (gate) return outcome; } }

    public bool Handled
    {
        get { lock (gate) return handled || (NativeEventArgs as OnePageClickableEventArgs)?.Handled == true; }
        set
        {
            if (!value) return;
            lock (gate) handled = true;
            if (NativeEventArgs is OnePageClickableEventArgs nested) nested.Handled = true;
        }
    }

    /// <summary>
    /// Records each forwarding surface once without depending on its value equality.
    /// </summary>
    public bool TryVisit(object surface)
    {
        if (surface is null) throw new ArgumentNullException(nameof(surface));
        lock (gate)
        {
            if (visited.Any(item => ReferenceEquals(item, surface))) return false;
            visited.Add(surface);
            return true;
        }
    }

    public void Defer()
    {
        lock (gate)
        {
            if (!dispatchOpen || outcome != OnePageClickableCompletion.Pending)
                throw new InvalidOperationException("Defer input during its routing callback.");
            deferred = true;
        }
    }

    public bool Complete() => Settle(OnePageClickableCompletion.Completed);

    /// <summary>
    /// Reports a real failure even if its input lifetime has already been superseded.
    /// </summary>
    public bool Fail(Exception error)
    {
        if (error is null) throw new ArgumentNullException(nameof(error));
        reportFault(error);
        lock (gate)
        {
            if (outcome != OnePageClickableCompletion.Pending) return false;
            outcome = OnePageClickableCompletion.Faulted;
            return completion.TrySetException(error);
        }
    }

    public TaskAwaiter GetAwaiter() => ((Task)completion.Task).GetAwaiter();

    internal void FinishDispatch()
    {
        lock (gate)
        {
            dispatchOpen = false;
            if (!deferred) Settle(OnePageClickableCompletion.Completed);
        }
    }

    internal bool Settle(OnePageClickableCompletion result)
    {
        lock (gate)
        {
            if (outcome != OnePageClickableCompletion.Pending) return false;
            outcome = result;
            dispatchOpen = false;
            return completion.TrySetResult(null);
        }
    }
}
