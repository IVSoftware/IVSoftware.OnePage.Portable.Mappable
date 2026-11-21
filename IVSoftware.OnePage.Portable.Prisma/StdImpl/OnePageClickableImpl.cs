using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.StdImpl
{
    /// <summary>
    /// Owns clickable gestures and dispatches them through the OnePage model.
    /// </summary>
    public class OnePageClickableImpl : OnePageMappableImpl, IOnePageClickable
    {
        public OnePageClickableImpl() { }

        public OnePageClickableImpl(IOnePagePlatformContext platformContext)
            : base(platformContext) { }

        protected override void OnIdentityInitializing(InitializingIdentityEventArgs e)
        {
            e.OnePageId = OnePageClickableId.Create.Auto();
            base.OnIdentityInitializing(e);
        }

        public event EventHandler? Clicked;
        public event EventHandler? Pressed;
        public event EventHandler? LongPressed;
        public event EventHandler? Released;

        public async Task PerformClickableEvent(object? sender, ClickableEventArgs e)
        {
            switch (e.EventType)
            {
                case ClickableEventType.Pressed:
                    Pressed?.Invoke(this, e);
                    WDTLongPress.StartOrRestart();
                    break;
                case ClickableEventType.Clicked:
                    Clicked?.Invoke(this, e);
                    break;
                case ClickableEventType.LongPressed:
                    LongPressed?.Invoke(this, e);
                    break;
                case ClickableEventType.Released:
                    Released?.Invoke(this, e);
                    WDTLongPress.Cancel();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(e), e.EventType, "Unknown clickable event.");
            }

            if (XOP.Parent is null)
            {
                return;
            }

            foreach (var ancestor in XOP.AncestorsAndSelf())
            {
                if (ancestor.To<IOnePageClickableSink>() is { } sink)
                {
                    await sink.SinkClickableEvent(this, e);
                    if (e.Handled)
                    {
                        break;
                    }
                }
            }
        }

        public bool WidthTracksHeight
        {
            get => _widthTracksHeight;
            set
            {
                if (_widthTracksHeight != value)
                {
                    _widthTracksHeight = value;
                    OnPropertyChanged();
                }
            }
        }
        private bool _widthTracksHeight;

        public string FontFamily
        {
            get => (PlatformContext as IOnePageClickable)?.FontFamily ?? _fontFamily;
            set
            {
                if (PlatformContext is IOnePageClickable platform)
                {
                    platform.FontFamily = value;
                }
                else if (_fontFamily != value)
                {
                    _fontFamily = value;
                    OnPropertyChanged();
                }
            }
        }
        private string _fontFamily = "onepage-icons";

        OnePageModifier IOnePageClickableSource.Modifiers
            => Framework.RaiseEvent(this, new ModifiersRequestEventArgs()).Modifiers;

        public TimeSpan LongPressDelay
        {
            get => _longPressDelay;
            set
            {
                if (_longPressDelay != value)
                {
                    _longPressDelay = value;
                    WDTLongPress.Interval = value;
                    OnPropertyChanged();
                }
            }
        }
        private TimeSpan _longPressDelay = TimeSpan.FromSeconds(0.4);

        public WatchdogTimer WDTLongPress
        {
            get
            {
                if (_wdtLongPress is null)
                {
                    _wdtLongPress = new WatchdogTimer { Interval = LongPressDelay };
                    _wdtLongPress.RanToCompletion += async (sender, _) =>
                    {
                        await PerformClickableEvent(
                            sender,
                            new ClickableEventArgs(ClickableEventType.LongPressed));
                    };
                }

                return _wdtLongPress;
            }
        }
        private WatchdogTimer? _wdtLongPress;
    }
}
