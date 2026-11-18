using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Laterals;
using IVSoftware.Portable.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Fixtures
{
    public enum NemesisIdentity { Home, Other }
    public enum NemesisOtherIdentity { Home }
    public enum NemesisRoot { NemesisChildren }
    public enum NemesisChildren { First, Second }

    /// <summary>
    /// Supplies a portable peer with no conventionally named platform implementation.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_HeadlessImpl : OnePageMappableImpl
    {
        public void PublishPortable(string propertyName) => OnPropertyChanged(propertyName);
    }

    /// <summary>
    /// Exercises declared identity initialization through the existing virtual lifecycle.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_DeclaredImpl : OnePageMappableImpl
    {
        public List<string> Lifecycle => _lifecycle ??= new List<string>();
        private List<string>? _lifecycle;

        protected override void OnIdentityInitializing(InitializingIdentityEventArgs e)
        {
            e.OnePageId = NemesisIdentity.Home;
            Lifecycle.Add("initializing:Home");
            base.OnIdentityInitializing(e);
        }

        protected override void OnIdentityInitialized(EventArgs e)
        {
            base.OnIdentityInitialized(e);
            Lifecycle.Add("initialized:" + XOP.ToOPID());
        }
    }

    /// <summary>
    /// Supplies an observable portable-contract platform adapter without a native dependency.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public abstract class Nemesis_PlatformAdapter : IOnePagePlatformContext
    {
        protected Nemesis_PlatformAdapter() { }
        protected Nemesis_PlatformAdapter(IOnePagePortableContext portable) => PortableContext = portable;

        public IOnePagePortableContext? PortableContext { get; protected set; }
        public IOnePagePlatformContext PlatformContext => this;
        public Enum OnePageId { get => PortableContext!.OnePageId; set => PortableContext!.OnePageId = value; }
        public XElement XOP => PortableContext!.XOP;
        public XElement PXOP { get => PortableContext!.PXOP; set => PortableContext!.PXOP = value; }
        public DualKeyLookup? DKL => PortableContext!.DKL;
        public void OnFrameworkAddedXOP(DualKeyLookup? lookup) => PortableContext!.OnFrameworkAddedXOP(lookup);

        public int SubscriberCount => _propertyChanged?.GetInvocationList().Length ?? 0;
        public event PropertyChangedEventHandler? PropertyChanged
        {
            add => _propertyChanged += value;
            remove => _propertyChanged -= value;
        }
        private PropertyChangedEventHandler? _propertyChanged;

        public void Publish(string propertyName) => Publish(new PropertyChangedEventArgs(propertyName));
        public void Publish(PropertyChangedEventArgs e) => _propertyChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Supplies explicit late attachment without participating in a naming family.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_ManualPlatform : Nemesis_PlatformAdapter
    {
        public Nemesis_ManualPlatform(IOnePagePortableContext portable) : base(portable) { }
    }

    /// <summary>
    /// Exercises both portable-first discovery and platform-first peer construction.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public class Nemesis_DiscoveredPeer : Nemesis_PlatformAdapter
    {
        public Nemesis_DiscoveredPeer()
        {
            CreationCount++;
            PortableContext = new Nemesis_DiscoveredPeerImpl(this);
        }

        public Nemesis_DiscoveredPeer(IOnePagePortableContext portable) : base(portable) => CreationCount++;
        public static int CreationCount { get; set; }
    }

    /// <summary>
    /// Supplies the conventionally paired portable implementation.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_DiscoveredPeerImpl : OnePageMappableImpl
    {
        public Nemesis_DiscoveredPeerImpl() { }
        public Nemesis_DiscoveredPeerImpl(IOnePagePlatformContext platform) : base(platform) { }
    }

    /// <summary>
    /// Proves a differently named subclass does not silently replace the exact-name match.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_DiscoveredPeerDescendant : Nemesis_DiscoveredPeer
    {
        public Nemesis_DiscoveredPeerDescendant(IOnePagePortableContext portable) : base(portable) { }
    }

    /// <summary>
    /// Supplies two unrelated exact-name matches for portable activation arbitration.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_AmbiguousPeerImpl : OnePageMappableImpl { }

    /// <summary>
    /// Exercises ordered explicit discovery hints without introducing a route registry.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    [OnePageDiscoveryHint("Nemesis_MissingPlatform", "Nemesis_DiscoveredPeer")]
    public sealed class Nemesis_HintedImpl : OnePageMappableImpl { }
}

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Fixtures.Left
{
    /// <summary>
    /// Supplies one of two unrelated implementations with the same conventional name.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_AmbiguousPeer : Nemesis_PlatformAdapter
    {
        public Nemesis_AmbiguousPeer(IOnePagePortableContext portable) : base(portable) { }
    }
}

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Fixtures.Right
{
    /// <summary>
    /// Supplies the other unrelated implementation with the same conventional name.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class Nemesis_AmbiguousPeer : Nemesis_PlatformAdapter
    {
        public Nemesis_AmbiguousPeer(IOnePagePortableContext portable) : base(portable) { }
    }
}
