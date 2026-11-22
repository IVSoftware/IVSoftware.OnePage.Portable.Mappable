using System.ComponentModel;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.StdImpl;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests;

/// <summary>
/// Nemesis-generated real-mappable specializations and synthetic platform adapters for construction verification.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; peer verification alongside the handwritten suite.
/// - The named bilateral pair exercises the real resolver and exact portable-context constructor.
/// - Platform adapters delegate identity and model state to the real portable implementation.
/// </remarks>
public static class Nemesis_MappableLifecycleFixtures
{
    public enum Identity { Chosen, SubscriberProposal, AfterBaseChoice, ComponentPayload }

    public static int PortableConstructionCount { get; private set; }
    public static int PlatformConstructionCount { get; private set; }

    /// <summary>
    /// Nemesis-generated portable component recording its real constructor identity phases.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class NemesisLifecycleBilateralImpl : OnePageLateralImpl, IOnePagePortableContext
    {
        public NemesisLifecycleBilateralImpl() => CompleteConstructor();

        public NemesisLifecycleBilateralImpl(IOnePagePlatformContext platform) : base(platform)
            => CompleteConstructor();

        public List<string> Trace { get; } = [];
        public InitializingIdentityEventArgs? InitializingArguments { get; private set; }
        public int CreationEventsDuringConstruction { get; private set; }

        void IOnePagePortableContext.OnPlatformPropertyChanged(PlatformPropertyChangedEventArgs e)
            => ((IOnePageLateral)this).RaisePortablePropertyChanged(e);

        protected override void OnIdentityInitializing(InitializingIdentityEventArgs e)
        {
            Trace.Add($"initializing:enter:platform={PlatformContext is not null}");
            e.OnePageId = Identity.Chosen;
            InitializingArguments = e;
            IdentityInitializing += OnInitializing;
            IdentityInitialized += OnInitialized;
            PropertyChanged += OnLocalPropertyChanged;
            XOP.Changed += OnXmlChanged;
            CreateComponent += OnCreateDuringConstruction;
            base.OnIdentityInitializing(e);
            Trace.Add($"initializing:after-base:{OnePageId}:{e.OnePageId}");
        }

        protected override void OnIdentityInitialized(EventArgs e)
        {
            Trace.Add($"initialized:enter:{OnePageId}");
            base.OnIdentityInitialized(e);
            Trace.Add("initialized:return");
        }

        private void CompleteConstructor()
        {
            PortableConstructionCount++;
            Trace.Add($"constructor:body:{OnePageId}");
            CreateComponent -= OnCreateDuringConstruction;
        }

        private void OnInitializing(object? sender, InitializingIdentityEventArgs e)
        {
            Trace.Add($"initializing:event:{OnePageId}:{e.OnePageId}");
            e.OnePageId = Identity.SubscriberProposal;
        }

        private void OnInitialized(object? sender, EventArgs e)
            => Trace.Add($"initialized:event:{OnePageId}:{XOP.ToOPID()}");

        private void OnLocalPropertyChanged(object? sender, PropertyChangedEventArgs e)
            => Trace.Add($"property:{e.PropertyName}:{OnePageId}");

        private void OnXmlChanged(object? sender, XObjectChangeEventArgs e)
        {
            if (sender is XAttribute attribute)
                Trace.Add($"xml:{e.ObjectChange}:{attribute.Name.LocalName}");
        }

        private void OnCreateDuringConstruction(object? sender, EventArgs e)
            => CreationEventsDuringConstruction++;
    }

    /// <summary>
    /// Nemesis-generated platform adapter supplying both supported construction directions.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// - Platform-first construction publishes its portable reference after that constructor returns.
    /// </remarks>
    public sealed class NemesisLifecycleBilateral : IOnePagePlatformContext
    {
        private NemesisLifecycleBilateralImpl _portable = null!;

        public NemesisLifecycleBilateral()
        {
            PlatformConstructionCount++;
            _portable = new NemesisLifecycleBilateralImpl(this);
            OriginalBinding = _portable.XOP.ReverseLookupXBA(_portable)!;
        }

        public NemesisLifecycleBilateral(IOnePagePortableContext portable)
        {
            PlatformConstructionCount++;
            _portable = (NemesisLifecycleBilateralImpl)portable;
            XOP.SetBoundAttributeValue(portable, "peer");
            OriginalBinding = (XBoundAttribute)XOP.Attribute("peer")!;
            ((IOnePageLateral)_portable).PlatformContext = this;
        }

        public XBoundAttribute OriginalBinding { get; }
        public Enum OnePageId { get => _portable.OnePageId; set => _portable.OnePageId = value; }
        public XElement XOP => _portable.XOP;
        public XElement PXOP { get => _portable.PXOP; set => _portable.PXOP = value; }
        public DualKeyLookup? DKL => _portable.DKL;
        public IOnePagePortableContext PortableContext => _portable;
        public IOnePagePlatformContext PlatformContext => this;
        IOnePagePortableContext? IOnePageLateral.PortableContext { get => _portable; set => _portable = (NemesisLifecycleBilateralImpl)value!; }
        IOnePagePlatformContext? IOnePageLateral.PlatformContext
        {
            get => this;
            set { if (!ReferenceEquals(value, this)) throw new InvalidOperationException("The platform fixture represents itself."); }
        }
        void IOnePageLateral.RaisePortablePropertyChanged(PlatformPropertyChangedEventArgs e)
            => ((IOnePageLateral)_portable).RaisePortablePropertyChanged(e);
        public event PropertyChangedEventHandler? PropertyChanged;

        public void Emit(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Nemesis-generated replacement adapter retaining an existing portable counterpart without constructing one.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// </remarks>
    public sealed class NemesisLifecycleReplacement : IOnePagePlatformContext
    {
        private IOnePagePortableContext? _portable;

        public NemesisLifecycleReplacement(IOnePagePortableContext? portable = null) => _portable = portable;

        public void Attach(IOnePagePortableContext portable) => _portable = portable;

        private IOnePagePortableContext Portable
            => _portable ?? throw new InvalidOperationException("The synthetic adapter has not retained its portable counterpart yet.");

        public Enum OnePageId { get => Portable.OnePageId; set => Portable.OnePageId = value; }
        public XElement XOP => Portable.XOP;
        public XElement PXOP { get => Portable.PXOP; set => Portable.PXOP = value; }
        public DualKeyLookup? DKL => Portable.DKL;
        public IOnePagePortableContext? PortableContext => _portable;
        public IOnePagePlatformContext PlatformContext => this;
        IOnePagePortableContext? IOnePageLateral.PortableContext { get => _portable; set => _portable = value; }
        IOnePagePlatformContext? IOnePageLateral.PlatformContext
        {
            get => this;
            set { if (!ReferenceEquals(value, this)) throw new InvalidOperationException("The platform fixture represents itself."); }
        }
        void IOnePageLateral.RaisePortablePropertyChanged(PlatformPropertyChangedEventArgs e)
            => ((IOnePageLateral)Portable).RaisePortablePropertyChanged(e);
        public event PropertyChangedEventHandler? PropertyChanged;

        public void Emit(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Nemesis-generated specialization choosing its identity after the base initializing event.
    /// </summary>
    /// <remarks>
    /// - Authorship: Nemesis; peer verification alongside the handwritten suite.
    /// - This is the ordering used by the historical ContentDeckManager override.
    /// </remarks>
    public sealed class NemesisLifecycleAfterBaseImpl : OnePageLateralImpl, IOnePagePortableContext
    {
        public NemesisLifecycleAfterBaseImpl(IOnePagePlatformContext platform) : base(platform)
        {
            Trace.Add($"constructor:body:{OnePageId}");
        }

        public List<string> Trace { get; } = [];
        public Enum? IdentitySeenInInitializingEvent { get; private set; }

        void IOnePagePortableContext.OnPlatformPropertyChanged(PlatformPropertyChangedEventArgs e)
            => ((IOnePageLateral)this).RaisePortablePropertyChanged(e);

        protected override void OnIdentityInitializing(InitializingIdentityEventArgs e)
        {
            Trace.Add("initializing:enter");
            IdentityInitializing += (_, _) =>
            {
                IdentitySeenInInitializingEvent = OnePageId;
                Trace.Add($"initializing:event:auto={OnePageId.IsAuto()}");
            };
            IdentityInitialized += (_, _) => Trace.Add($"initialized:event:{OnePageId}:{XOP.ToOPID()}");
            base.OnIdentityInitializing(e);
            Trace.Add($"initializing:after-base:auto={OnePageId.IsAuto()}");
            OnePageId = Identity.AfterBaseChoice;
            Trace.Add($"initializing:after-choice:{OnePageId}");
        }
    }
}
