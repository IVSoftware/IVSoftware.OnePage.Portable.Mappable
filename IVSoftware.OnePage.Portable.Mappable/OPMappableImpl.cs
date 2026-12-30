using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Deck;
using IVSoftware.OnePage.Portable.Interface.Framework;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.Mappable.Policies;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using StdOnePageXAttributeName = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageXAttributeName;
using StdOnePageXElementName = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageXElementName;
using XBoundExtensions = IVSoftware.Portable.Xml.Linq.XBoundObject.Extensions;

namespace IVSoftware.OnePage.Portable.Mappable
{

    [JsonObject(MemberSerialization.OptIn), Agent(AgentGuidance.ExplicitlyNotApproved)]
    public abstract partial class OPMappableImpl
    : IOnePageMappable
    , IOnePagePortableContext
    {
        /// <summary>
        /// Discovers the platform peer during portable-first construction.
        /// </summary>
        public OPMappableImpl() : this(null) { }

        /// <summary>
        /// Retains the supplied platform peer or discovers one during construction.
        /// </summary>
        public OPMappableImpl(IOnePagePlatformContext? platformContext)
            : this(platformContext, selfBind: true) { }

        [OnePageSkill("Identity resolution before admission",
            "Ordinary self-binding components capture the active tab's DKL before a platform setter can read XOP or change tabs.",
            "A supplied platform peer receives its PortableContext immediately. Self-binding precedes InitializeAsync. Await Ready for portable initialization work.",
            "An indexed XOP can still be detached. A headless declaration can reserve an OPID before a component exists. Decide parentage separately.",
            "Construction-order independence applies within one lookup scope. If the declaration arrives first, the component adopts its XOP. If the component arrives first, the deck reconciles the declaration with the retained XOP.")]
        [OnePageSkill("EUD self-provisioning through ObjectBound",
            "Use a deterministic DefaultOnePageId when identity must be known at construction. A later XAML OnePageId assignment can change which XOP the component retains.",
            "For bespoke placement, subscribe to XBoundAttribute.ObjectBound before construction. The sender is the XElement and the bound attribute's Tag identifies the participant.",
            "Self-binding can raise this event outside Framework.Model. Use it when the application must intervene in placement. Ordinary DKL registration is automatic.")]
        protected OPMappableImpl(IOnePagePlatformContext? platformContext, bool selfBind, XElement? lateral = null)
        {
            // A lateral shares the retained node before either peer can observe XOP.
            _xop = lateral!;
            // Capture the tab before a platform setter can read XOP or change tabs.
            // Lookup owners construct their own scopes. Host admission is cancellable.
            if (selfBind && this is not (IOnePageTabManager or IOnePageTab or IOnePageDeck or IOnePageTabPresentation))
            {
                var tabs = Framework.Tabs;
                _dkl = tabs.DKL[tabs.ActiveTab];
            }
            if (platformContext is not null)
            {
                PlatformContext = platformContext;
                // C R I T I C A L
                // Make it possible to access XOP *immediately*
                PlatformContext.PortableContext = this;
            }
            Framework.FrameworkEventRaised += OnFrameworkEvent;
            if (selfBind) this.WithSelfBind();
            var initialization = InitializeAsync();

            if (selfBind && PlatformContext is null)
            {
                var preview = PreviewTypeEventArgs.Raise(
                    new FrameworkEventSender(this, StdFrameworkEventId.PreviewType),
                    new PreviewTypeEventArgs(this));

                if (preview.BestPlatformContext is { } platformType)
                {
                    if (platformType.GetConstructor([typeof(IOnePagePortableContext)]) is { } ctor)
                    {
                        PlatformContext = (IOnePagePlatformContext)ctor.Invoke([this]);
                    }
                    else
                    {
                        this.ThrowHard<MissingMethodException>(
                            $"{platformType.FullName} requires a public constructor accepting IOnePagePortableContext.");
                    }
                }
            }

            initialization
                .GetAwaiter()
                .OnCompleted(() => _tcsReady.TrySetResult(new()));
        }

        public Task Ready => _tcsReady.Task;
        private TaskCompletionSource<object> _tcsReady = new();

        protected virtual async Task InitializeAsync()
        {
            await Task.CompletedTask;
        }

        /// <summary>
        /// Dispatches only events declared by this instance's class or OnePage identity.
        /// </summary>
        protected virtual void OnFrameworkEvent(object sender, EventArgs e)
        {
            if (sender is FrameworkEventSender fes)
            {
                switch (fes.EventId)
                {
                    // A whole subtree can join a live deck through XML without a PXOP setter.
                    case StdFrameworkEventId.XElementChanged
                        when e is XObjectChangeEventArgs { ObjectChange: XObjectChange.Add }
                            && _dkl is not null && ReferenceEquals(fes.Sender, _xop):
                        AdoptLookup(_xop, _xop.AncestorOfType<IOnePageDualKeyLookup>());
                        break;
                    case StdFrameworkEventId.BackNavigate:
                        OnBackNavigate(fes.Sender, e);
                        break;
                }
            }
        }

        /// <summary>
        /// Handles Back navigation for instances that explicitly declare that event.
        /// </summary>
        protected virtual void OnBackNavigate(object? sender, EventArgs e) { }

        /// <summary>
        /// Resolves and retains the portable instance's most-derived OnePage interface, regardless of visibility.
        /// </summary>
        public Type? DerivedOnePageInterface
            => _derivedOnePageInterface ??= GetType().GetDerivedIMappable();

        private Type? _derivedOnePageInterface;

        [JsonProperty]
        public Enum OnePageId
        {
            // A read is observation only. Do not restore lazy identity initialization here.
            get => 
                _onePageId 
                ?? DefaultOnePageId;

            set
            {
                if (Equals(_onePageId, value))
                {
                    // Benign reentry.
                }
                else if (_onePageId is null || _onePageId.IsAuto())
                {
                    var lookup = DKL;
                    var original = XOP;
                    if (!value.IsAuto() && !PortableFrameworkExtensions.IgnoresDualKeyLookup(value) &&
                        lookup is not null && lookup.TryGetValue(value, out var canonical) &&
                        !ReferenceEquals(original, canonical))
                    {
                        // XAML may supply the declaration after the platform peer has attached.
                        using (Framework.ModelChangeAuthorityHost.RequestAuthority(ModelChangeAuthority.Bootstrap))
                        {
                            if (!ReferenceEquals(original.MergeTo(canonical), canonical)) return;
                            _xop = canonical;
                            lookup.Remove(original);
                        }
                    }
                    XOP.WithBoundOPID(value);
                    if (!Equals(XOP.ToOPID(), value)) return;

                    _onePageId = value;
                    XOP.ExecuteUpgradeOPID(value, lookup);
                    if (!ReferenceEquals(original, XOP)) OnPropertyChanged(nameof(XOP));
                    OnPropertyChanged();
                }
                else
                {
                    this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                    return;
                }
            }
        }
        // Allocate the provisional identity once per construction, never on a property read.
        Enum _onePageId = null!;

        /// <summary>
        /// Getter fallback if null.
        /// </summary>
        [Careful("Don't change. The idea is to have NO INCREMENT here is overridden. Straight { get; } would subvert.")]
        public virtual Enum DefaultOnePageId
        {
            get
            {
                if (_defaultOnePageId is null)
                {
                    _defaultOnePageId = OnePageMappableId.Create.Auto();
                }
                return _defaultOnePageId;
            }
        }
        Enum? _defaultOnePageId = null;


        [OnePageSkill("Factory Getter",
            "Encapsulation defines a Factory Getter. Callers read one property to obtain a ready-to-use object without knowing how to construct or configure it.",
            "Keep setup such as CreateTable inline in the getter. For longer setup, use local functions inside the getter's L o c a l F x region (oplfx). Retain the instance only after setup succeeds.",
            "On first access an ordinary component reuses the XOP indexed by its OPID in the captured tab or creates a detached XOP. Only eligible identities are indexed.",
            "Lazy initialization describes timing. The containing owner determines scope and lifetime.",
            "Use svp for getter-only ownership. Use svph to accept replacements and raise OnPropertyChanged on change. A supplied instance can bypass the factory and must satisfy the owner's setup contract.")]
        public XElement XOP
        {
            get
            {
                if (_xop is null)
                {
                    var id = OnePageId;
                    if (_dkl is not null && !PortableFrameworkExtensions.IgnoresDualKeyLookup(id) &&
                        _dkl.TryGetValue(id, out var existing))
                    {
                        _xop = existing;
                        _xop.WithBoundOPID(id);
                    }
                    else
                    {
                        _xop = new XElement(nameof(StdOnePageXElementName.xop));
                        _xop.ExecuteUpgradeOPID(id, _dkl);
                    }
                }
                return _xop;
            }
            // Called by PXOP setter.
            private set
            {
                if (value is not null && !IsImmutable)
                {
                    if (!Equals(_xop, value))
                    {
                        var merged = _xop.MergeTo(value);
                        if (!ReferenceEquals(merged, value)) return;
                        _xop = merged;
                        OnPropertyChanged();
                    }
                    if (_xop.Parent is not null)
                    {
                        PXOP = _xop.Parent;
                    }
                }
                else
                {
                    this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                    return;
                }
            }
        }

        /// <summary>Release a proposed lateral when admission was cancelled or superseded.</summary>
        protected void ReleaseLateral()
        {
            _xop = null!;
            Framework.FrameworkEventRaised -= OnFrameworkEvent;
        }

        XElement _xop = null!;
        private bool IsImmutable =>
            XOP.Parent is not null && // i.e. the ACTUAL parent in the model as opposed to PXOP
            !OnePageId.IsAuto();

        /// <summary>
        /// PXOP is 'never null' by design so that 
        /// the AncestorOfType method works even when 
        /// </summary>
        public XElement PXOP
        {
            get => XOP.Parent ?? XOP;
            set
            {
                if (ReferenceEquals(PXOP, value))
                {
                    // Benign reentry.
                }
                else if (XOP.ToOPID() is not { } opid ||
                         opid.GetType().Name.IndexOf("Reserved", StringComparison.Ordinal) >= 0)
                {
                    this.ThrowPolicyException(EUDContractPolicy.IdError);
                    return;
                }
                else if (IsImmutable)
                {
                    this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                    return;
                }
                else
                {
                    if (OnParentChanged(value, EventArgs.Empty))
                    {
                        OnPropertyChanged();
                    }
                }
            }
        }

        /// <summary>
        /// Returns this instance as the portable context.
        /// </summary>
        public IOnePagePortableContext PortableContext => this;

        /// <summary>
        /// Allows the platform peer to attach through the portable role.
        /// </summary>
        IOnePagePlatformContext? IOnePagePortableContext.PlatformContext
        {
            get => PlatformContext;
            // Explicit peer management
            set => PlatformContext = value;
        }

        public IOnePagePlatformContext? PlatformContext
        {
            get => _platformContext;

            [Careful("Explicit call only")]
            private set
            {
                if (value is null)
                {
                    this.ThrowFramework<InvalidOperationException>($"{nameof(PlatformContext)} cannot be affirmatively set to null.");
                }
                else
                {
                    if (_platformContext is not null)
                    {
                        if (ReferenceEquals(value, _platformContext))
                        {   /* G T K */
                            // Benign reentry.
                            // Bilateral construction is essentially a token ring
                            // where the circularity stops here.
                        }
                        else
                        {
                            this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                        }
                    }
                    else
                    {
                        PlatformContext?.PropertyChanged -= OnPlatformPropertyChanged;
                        PlatformContext?.PlatformComponentCreated -= OnPlatformComponentCreated;
                        _platformContext = value;
                        PlatformContext?.PropertyChanged += OnPlatformPropertyChanged;
                        PlatformContext?.PlatformComponentCreated += OnPlatformComponentCreated;
                        // Offline dequeue is a consequence of INPC on PlatformContext
                        OnPropertyChanged();
                    }
                }
            }
        }
        /// <summary>
        /// Responds to native creation or recreation reported by the attached platform peer.
        /// </summary>
        /// <remarks>
        /// Runs on the platform UI thread; native-specific work remains with the platform adapter.
        /// </remarks>
        protected virtual void OnPlatformComponentCreated(object? sender, EventArgs e)
        {
        }

        IOnePagePlatformContext? _platformContext = default;
        private PCIOfflineQueue? _offlineQueue = new();


        /// <summary>
        /// Adopts the requested parent and reports whether canonical-node admission succeeded.
        /// </summary>
        [OnePageSkill("Canonical XOP adoption and lateral participation",
            "When the requested parent already has the canonical child for this OPID, preserve that child's identity and parent. Merge eligible bindings into it and let the incoming component adopt it.",
            "Re-read the component's XOP after adoption. Verify reference equality, both lookup directions and retirement of the provisional pair.",
            "Preserve existing merge policy. Do not assume every independent lookup can transfer its entries.")]
        protected virtual bool OnParentChanged(XElement requestedParent, EventArgs e)
        {
            if (requestedParent is null)
            {
                throw new ArgumentNullException(nameof(requestedParent));
            }

            var original = XOP;
            if (
                requestedParent
                .Elements()
                .SingleOrDefault(element => Equals(element.ToOPID(), OnePageId))
                is { } mergeTo)
            {
                var merged = _xop.MergeTo(mergeTo);
                if (!ReferenceEquals(merged, mergeTo))
                {
                    return false;
                }

                _xop = merged;
            }
            else
            {
                // Detach first so Add moves the owned node instead of cloning it.
                if (XOP.Parent is not null)
                {
                    XOP.Remove();
                }

                requestedParent.Add(XOP);
            }

            AdoptLookup(original, XOP.AncestorOfType<IOnePageDualKeyLookup>() ?? _dkl);

            // The SDK provider owns auditing; assigned interface implementations need not derive from it.
            (DKL as DualKeyLookup)?.StartOrRestartDLKAuditWDT();

            return true;
        }

        /// <summary>
        /// Reconcile a detached registration with the actual node and scope after admission.
        /// </summary>
        private void AdoptLookup(XElement original, IOnePageDualKeyLookup? owner)
        {
            if (_dkl is null || owner is null ||
                (ReferenceEquals(original, XOP) && ReferenceEquals(owner, _dkl))) return;

            _dkl.Remove(original);
            DKL = owner;
            if (XOP.CanUpgradeOPID(out var best, owner).ToBoolean(out CanUpgradeOPIDResult _))
                XOP.ExecuteUpgradeOPID(best!, owner);
        }

        /// <summary>
        /// Retains the construction tab's lookup until admission establishes a local owner.
        /// </summary>
        /// <remarks>
        /// Overrides may establish a local lookup scope. Clearing the stored value
        /// permits ancestor discovery on a subsequent read.
        /// </remarks>
        public virtual Interface.Mappable.IOnePageDualKeyLookup? DKL
        {
            get
            {
                if (_dkl is null)
                {
                    _dkl = XOP.AncestorOfType<Collections.OPDualKeyLookupImpl>();
                    if (_dkl is not null)
                    {
                        OnPropertyChanged();
                    }
                }
                return _dkl;
            }
            set
            {
                if (!Equals(_dkl, value))
                {
                    _dkl = value;
                    OnPropertyChanged();
                }
            }
        }
        Interface.Mappable.IOnePageDualKeyLookup? _dkl = null;

        /// <summary>
        /// Retains the single authority dictionary shared with the platform peer.
        /// </summary>
        public PCIAuthorityDictionary PCIAuthorities { get; } = new();

        IOnePagePCIAuthorityDictionary IOnePagePortableContext.PCIAuthorities => PCIAuthorities;

        /// <summary>
        /// Raises a local notification for a property owned by this instance.
        /// </summary>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            OnPropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Participates in property authority and retains local changes until platform attachment.
        /// </summary>
        protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            var auth = PCIAuthorities[e.PropertyName ?? string.Empty];
            using (auth.RequestAuthority(Provenance.Portable))
            {
                // Only this endpoint's own changes enter its outgoing publication path.
                if (ReferenceEquals(sender, this))
                {
                    if (auth.Authority == Provenance.Portable &&
                        PlatformContext is null &&
                        e.PropertyName != nameof(PlatformContext))
                    {
                        if (_offlineQueue is null)
                        {
                            this.ThrowHard<NullReferenceException>(
                                "Expecting queue to still exist. Rehydrating it is illegal.");
                        }
                        else
                        {
                            _offlineQueue.Enqueue(e);
                        }
                    }

                    PropertyChanged?.Invoke(sender, e);
                }

                switch (e.PropertyName)
                {
                    case nameof(PlatformContext):
                        OnPlatformContextChanged();
                        break;
                }
            }
        }

        /// <summary>
        /// Publishes native-owned changes while participating through the shared portable authority.
        /// </summary>
        public void OnPlatformPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            var auth = PCIAuthorities[e.PropertyName ?? string.Empty];
            var returningAlias = auth.HasRequestedAuthority(Provenance.Platform) &&
                PlatformContext is { } platform &&
                GetDeclaredPlatformPropertyExchange(platform, e.PropertyName, _ => true) is { } exchange &&
                exchange.Platform != exchange.Portable && e.PropertyName == exchange.Portable;
            if (auth.Authority != Provenance.Native || returningAlias)
            {
                return;
            }

            using (auth.RequestAuthority(Provenance.Portable))
            {
                PropertyChanged?.Invoke(sender, e);
            }
        }

        /// <summary>
        /// Replays pending portable notifications once, after the platform peer is attached.
        /// </summary>
        [AgentSkill(
            "LFX Encapsulation",
            "LFX is shorthand for Local Function Encapsulation.",
            "When practical, encapsulate supporting implementation details within the lexical scope of their sole consumer.",
            "Use the oplfx snippet to organize these local functions.",
            "Methods, constructors and property accessors are all candidates.")]
        protected virtual void OnPlatformContextChanged()
        {
            if (PlatformContext is null || _offlineQueue is not { } offlineQueue)
            {
                return;
            }

            var pending = offlineQueue.DequeueAllAndDispose(onDispose: ()=> _offlineQueue = null);

            while (localTryDequeue(out var e))
            {
                var auth = PCIAuthorities[e.PropertyName ?? string.Empty];
                using (auth.RequestAuthority(Provenance.Portable))
                {
                    PropertyChanged?.Invoke(this, e);
                }
            }

            #region L o c a l F x
            bool localTryDequeue(out PropertyChangedEventArgs item)
            {
                if (pending.Count > 0)
                {
                    item = pending.Dequeue();
                    return true;
                }

                item = default!;
                return false;
            }
            #endregion L o c a l F x
        }

        void IOnePagePortableContext.RaiseEvent<T>(object? sender, T e)
        {
            OnPlatformContextRaiseEvent(sender, e);
        }

        protected virtual void OnPlatformContextRaiseEvent<T>(object? sender, T e)
        { }


        /// <summary>
        /// Peers must maintain separate events. Either must function without the other.
        /// </summary>
        [Careful("Do not cross-subscribe")]
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
