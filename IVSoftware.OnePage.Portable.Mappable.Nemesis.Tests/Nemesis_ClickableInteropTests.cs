using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.StdImpl;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests;

/// <summary>
/// Verifies modifier requests and property change interop on the maintained clickable.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// </remarks>
[TestClass]
public sealed class Nemesis_ClickableInteropTests
{
    [TestMethod]
    public void ModifiersRequestsCurrentFlagsForTheActualClickableOnEveryRead()
    {
        IOnePageClickable clickable = new OnePageClickableImpl();
        Assert.AreEqual(default(OnePageModifier), clickable.Modifiers);

        var requested = OnePageModifier.Control | OnePageModifier.Shift;
        var requests = new List<(object? Sender, ModifiersRequestEventArgs Args)>();
        Framework.ModifiersRequest += OnModifiersRequest;
        try
        {
            Assert.AreEqual(requested, clickable.Modifiers);
            requested = OnePageModifier.Alt;
            Assert.AreEqual(requested, clickable.Modifiers);

            Assert.HasCount(2, requests);
            Assert.AreSame(clickable, requests[0].Sender);
            Assert.AreSame(clickable, requests[1].Sender);
            Assert.AreNotSame(requests[0].Args, requests[1].Args);
        }
        finally
        {
            Framework.ModifiersRequest -= OnModifiersRequest;
        }

        Assert.AreEqual(default(OnePageModifier), clickable.Modifiers);

        void OnModifiersRequest(object? sender, ModifiersRequestEventArgs e)
        {
            requests.Add((sender, e));
            e.Modifiers = requested;
        }
    }

    [TestMethod]
    public void ClickablePropertyChangesCrossTheRetainedPairOnceWithTheirOriginalArgs()
    {
        var platform = new Nemesis_ClickablePlatform();
        var impl = platform.PortableContext;
        IOnePageClickable clickable = impl;
        Assert.AreSame(impl, ((IOnePagePlatformContext)platform).PortableContext);
        Assert.AreSame(platform, clickable.PlatformContext);
        Assert.AreSame(clickable.XOP, platform.XOP);

        var portableEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        var platformEvents = new List<(object? Sender, PropertyChangedEventArgs Args)>();
        clickable.PropertyChanged += (sender, e) => portableEvents.Add((sender, e));
        platform.PropertyChanged += (sender, e) => platformEvents.Add((sender, e));

        clickable.WidthTracksHeight = true;
        clickable.WidthTracksHeight = true;
        clickable.FontFamily = "fixture-font";
        clickable.FontFamily = "fixture-font";
        var longPressDelay = TimeSpan.FromSeconds(1);
        impl.LongPressDelay = longPressDelay;
        impl.LongPressDelay = longPressDelay;
        var nativeChange = new PlatformPropertyChangedEventArgs(platform, nameof(IOnePageClickable.FontFamily));
        platform.Emit(nativeChange);

        Assert.IsTrue(clickable.WidthTracksHeight);
        Assert.AreEqual("fixture-font", clickable.FontFamily);
        Assert.AreEqual(longPressDelay, impl.LongPressDelay);
        const string expected = """
            PortablePropertyChangedEventArgs:WidthTracksHeight
            PortablePropertyChangedEventArgs:FontFamily
            PortablePropertyChangedEventArgs:LongPressDelay
            PlatformPropertyChangedEventArgs:FontFamily
            """;
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), Snapshot(portableEvents));
        Assert.AreEqual(expected.ReplaceLineEndings("\n"), Snapshot(platformEvents));
        for (var index = 0; index < 3; index++)
        {
            Assert.AreSame(clickable, portableEvents[index].Sender);
            Assert.AreSame(clickable, platformEvents[index].Sender);
            Assert.AreSame(portableEvents[index].Args, platformEvents[index].Args);
        }
        Assert.AreSame(platform, portableEvents[3].Sender);
        Assert.AreSame(platform, platformEvents[3].Sender);
        Assert.AreSame(nativeChange, portableEvents[3].Args);
        Assert.AreSame(nativeChange, platformEvents[3].Args);

        static string Snapshot(IEnumerable<(object? Sender, PropertyChangedEventArgs Args)> events)
            => string.Join("\n", events.Select(entry => $"{entry.Args.GetType().Name}:{entry.Args.PropertyName}"));
    }

    /// <summary>
    /// Retains the maintained clickable and publishes platform-origin property changes.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer fixture alongside the handwritten suite.
    /// </remarks>
    private sealed class Nemesis_ClickablePlatform : IOnePagePlatformContext
    {
        public Nemesis_ClickablePlatform() => PortableContext = new OnePageClickableImpl(this);

        public OnePageClickableImpl PortableContext { get; }
        public IOnePagePlatformContext PlatformContext => this;
        public Enum OnePageId
        {
            get => PortableContext.OnePageId;
            set => PortableContext.OnePageId = value;
        }
        public XElement XOP => PortableContext.XOP;
        public XElement PXOP
        {
            get => PortableContext.PXOP;
            set => PortableContext.PXOP = value;
        }
        public DualKeyLookup? DKL => PortableContext.DKL;
        IOnePagePortableContext IOnePageMappable.PortableContext => PortableContext;

        IOnePagePortableContext? IOnePagePlatformContext.PortableContext
        {
            get => PortableContext;
            set
            {
                if (!ReferenceEquals(value, PortableContext))
                    throw new InvalidOperationException("The fixture retains its original clickable.");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void Emit(PlatformPropertyChangedEventArgs e) => PropertyChanged?.Invoke(this, e);

        void IOnePagePlatformContext.OnPortablePropertyChanged(object? sender, PortablePropertyChangedEventArgs e)
            => PropertyChanged?.Invoke(sender, e);
    }
}
