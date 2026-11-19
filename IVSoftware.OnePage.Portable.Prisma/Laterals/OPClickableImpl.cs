using System.Threading;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.Events;

namespace IVSoftware.OnePage.Portable.Laterals;

/// <summary>
/// Owns portable clickable input, bounded hold recognition, and awaitable delivery.
/// </summary>
/// <remarks>
/// The platform supplies dispatch to the owning context. Native input and property
/// changes belong on that context; deferred work may complete from another thread.
/// The application model, glyph rendering, and command/result policy remain separate.
/// CancelInput settles outstanding input normally and rejects obsolete hold callbacks.
/// Hold expiration only retires gesture tracking; it does not supersede deferred work.
/// </remarks>
public class OPClickableImpl : OnePageMappableImpl, IOnePageClickable
{
    /// <summary>
    /// Creates portable behavior and its optional platform lateral on the current context.
    /// </summary>
    public OPClickableImpl() : this(CreateDispatch()) { }

    /// <summary>
    /// Creates clickable behavior with the owning context's dispatcher.
    /// </summary>
    public OPClickableImpl(Action<Action> dispatch)
    {
        this.dispatch = dispatch ?? throw new ArgumentNullException(nameof(dispatch));
        inputReady = true;
    }

    /// <summary>
    /// Adopts the platform lateral that initiated this exact clickable pair.
    /// </summary>
    public OPClickableImpl(IOnePagePlatformContext platform, Action<Action> dispatch) : base(platform)
    {
        this.dispatch = dispatch ?? throw new ArgumentNullException(nameof(dispatch));
        inputReady = true;
    }

    private readonly Action<Action> dispatch;
    private readonly IVSoftware.Portable.WatchdogTimer longPress = new();
    private readonly HashSet<OnePageClickableEventArgs> pending = new();
    private bool inputReady;
    private long pressRevision;
    private Enum? glyphKey;
    private TimeSpan longPressedDelay = TimeSpan.FromMilliseconds(500);

    /// <summary>
    /// Overrides glyph discovery independently of the operation's identity.
    /// </summary>
    public Enum? GlyphKey
    {
        get => glyphKey;
        set
        {
            if (Equals(glyphKey, value)) return;
            CancelInput();
            glyphKey = value;
            OnPropertyChanged();
        }
    }

    public TimeSpan LongPressedDelay
    {
        get => longPressedDelay;
        set
        {
            if (value <= TimeSpan.Zero || value.TotalMilliseconds > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(value));
            if (value == longPressedDelay) return;
            CancelInput();
            longPressedDelay = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// Tracks the logical hold until release, click, cancellation, or its recognition deadline.
    /// </summary>
    public bool IsPressed { get; private set; }

    /// <summary>
    /// Preserves hold recognition through release so the following click retains its meaning.
    /// </summary>
    public bool IsLongPressDetected { get; private set; }

    public Exception? LastError { get; private set; }

    /// <summary>
    /// Receives input synchronously and may defer its completion through the arguments.
    /// </summary>
    public Action<OnePageClickableEventArgs>? ClickableEventHandler { get; set; }

    /// <summary>
    /// Qualifies input on its owning context, including when a pending hold expires.
    /// </summary>
    public Func<bool>? InputEligibility { get; set; }

    public event Action<Exception>? InputFailed;

    /// <summary>
    /// Qualifies native input, snapshots its identity, and awaits owned completion.
    /// </summary>
    public async Task PerformClickableEventAsync(object sender, EventArgs nativeEventArgs,
        OnePageClickableEventType eventType)
    {
        if (sender is null) throw new ArgumentNullException(nameof(sender));
        if (nativeEventArgs is null) throw new ArgumentNullException(nameof(nativeEventArgs));
        if (InputEligibility?.Invoke() == false)
        {
            if (eventType == OnePageClickableEventType.LongPressed)
            {
                // A hold deadline ends gesture tracking without taking over deferred work.
                StopHold();
                SetLongPressDetected(false);
            }
            else CancelInput();
            return;
        }
        switch (eventType)
        {
            case OnePageClickableEventType.Pressed:
                if (IsPressed) return;
                SetLongPressDetected(false);
                IsPressed = true;
                OnPropertyChanged(nameof(IsPressed));
                var revision = ++pressRevision;
                longPress.Interval = LongPressedDelay;
                longPress.StartOrRestart(() => dispatch(() =>
                {
                    if (IsPressed && revision == pressRevision)
                        _ = DeliverLongPressAsync(sender, nativeEventArgs);
                }));
                break;
            case OnePageClickableEventType.Released:
                // Native release remains meaningful after the logical hold has expired.
                StopHold();
                break;
            case OnePageClickableEventType.Clicked:
                // Accessibility and keyboard activation need not have a preceding press.
                StopHold();
                break;
            case OnePageClickableEventType.LongPressed:
                if (!IsPressed || IsLongPressDetected) return;
                SetLongPressDetected(true);
                StopHold();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(eventType));
        }

        var input = new OnePageClickableEventArgs(sender, nativeEventArgs, eventType,
            OPID, GlyphKey, IsLongPressDetected, ReportFailure);
        if (eventType == OnePageClickableEventType.Clicked) SetLongPressDetected(false);
        lock (pending) pending.Add(input);
        try
        {
            try { ClickableEventHandler?.Invoke(input); }
            catch (Exception fault) { input.Fail(fault); }
            input.FinishDispatch();
            await input;
        }
        finally
        {
            lock (pending) pending.Remove(input);
            input.Settle(OnePageClickableCompletion.Completed);
        }
    }

    private async Task DeliverLongPressAsync(object sender, EventArgs nativeEventArgs)
    {
        try { await PerformClickableEventAsync(sender, nativeEventArgs, OnePageClickableEventType.LongPressed); }
        catch (Exception fault) { ReportFailure(fault); }
    }

    /// <summary>
    /// Records actual input failures, including deferred faults after supersession.
    /// </summary>
    public void ReportFailure(Exception fault)
    {
        if (fault is null) throw new ArgumentNullException(nameof(fault));
        dispatch(() =>
        {
            if (ReferenceEquals(LastError, fault)) return;
            LastError = fault;
            OnPropertyChanged(nameof(LastError));
            System.Diagnostics.Debug.WriteLine(fault);
            InputFailed?.Invoke(fault);
        });
    }

    /// <summary>
    /// Settles detached, disabled, or reconfigured input without cancellation exceptions.
    /// </summary>
    public void CancelInput()
    {
        StopHold();
        SetLongPressDetected(false);
        OnePageClickableEventArgs[] snapshot;
        lock (pending) snapshot = pending.ToArray();
        foreach (var input in snapshot)
            input.Settle(OnePageClickableCompletion.Superseded);
    }

    private void StopHold()
    {
        ++pressRevision;
        longPress.Cancel();
        if (!IsPressed) return;
        IsPressed = false;
        OnPropertyChanged(nameof(IsPressed));
    }

    private void SetLongPressDetected(bool value)
    {
        if (IsLongPressDetected == value) return;
        IsLongPressDetected = value;
        OnPropertyChanged(nameof(IsLongPressDetected));
    }

    private static Action<Action> CreateDispatch()
    {
        var context = SynchronizationContext.Current;
        return action =>
        {
            if (context is null || ReferenceEquals(context, SynchronizationContext.Current)) action();
            else context.Post(state => ((Action)state!).Invoke(), action);
        };
    }

    /// <summary>
    /// Supersedes input when the foundation promotes this clickable's provisional identity.
    /// </summary>
    protected override void OnPropertyChanged(System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (inputReady && e.PropertyName == nameof(OPID))
        {
            CancelInput();
        }
        base.OnPropertyChanged(e);
    }
}
