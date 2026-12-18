using StdOnePageXAttributeName = IVSoftware.OnePage.Portable.Interface.Enums.StdOnePageXAttributeName;
using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.OnePage.Portable.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.Mappable.Policies;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using Newtonsoft.Json;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using StdOnePageXElementName = IVSoftware.OnePage.Portable.Interface.Enums.StdOnePageXElementName;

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
        {
            XOP.Add(XBA);
            if (platformContext is null)
            {                
                if (Framework.RaiseEvent(this.AsFrameworkEventSender((Enum)FrameworkEvent.PreviewType), new PreviewTypeEventArgs(this)).BestPlatformContext is { } platformType)
                {
                    if (platformType.GetConstructor([typeof(IOnePagePortableContext)]) is { } ctor)
                    {
                        platformContext = (IOnePagePlatformContext)ctor.Invoke([this]);
                    }
                    else
                    {
                        this.ThrowHard<MissingMethodException>(
                            $"{platformType.FullName} requires a public constructor accepting IOnePagePortableContext.");
                    }
                }
            }

            // A headless Impl is valid when discovery finds no platform type.
            if (platformContext is not null)
            {
                PlatformContext = platformContext;
            }

            _frameworkEventRegistrationReady = true;
            UpdateFrameworkEventSubscription();

            // Abstract! No need to claim
            // this.Claim(StdOnePageXAttributeName.opm);
        }

        /// <summary>
        /// Dispatches only events declared by this instance's class or OnePage identity.
        /// </summary>
        protected virtual void OnFrameworkEvent(FrameworkEventSender sender, EventArgs e)
        {
            switch (sender.EventId)
            {
                case FrameworkEvent.BackNavigate:
                    OnBackNavigate(sender, e);
                    break;
            }
        }

        /// <summary>
        /// Handles Back navigation for instances that explicitly declare that event.
        /// </summary>
        protected virtual void OnBackNavigate(object sender, EventArgs e) { }

        private static readonly ConcurrentDictionary<MemberInfo, Enum[]> _frameworkEventDeclarations = new();
        private HashSet<Enum>? _frameworkEventIds;
        private EventHandler? _frameworkEventHandler;
        private bool _frameworkEventRegistrationReady;

        /// <summary>
        /// Retains one subscription only while the class or assigned identity declares framework events.
        /// </summary>
        /// <remarks>
        /// Declarations are cached by type or member; instance registration is refreshed after identity assignment.
        /// The subscription lasts with the opted-in instance and is removed if its declarations become empty.
        /// </remarks>
        private void UpdateFrameworkEventSubscription()
        {
            if (!_frameworkEventRegistrationReady) return;

            HashSet<Enum>? declarations = null;
            localInclude(GetType(), ref declarations);
            if (_onePageId is { } opid)
            {
                localInclude(opid.GetType(), ref declarations);
                if (opid.GetType().GetField(opid.ToString()) is { } member)
                    localInclude(member, ref declarations);
            }
            _frameworkEventIds = declarations;

            if (declarations is not null)
            {
                if (_frameworkEventHandler is null)
                {
                    _frameworkEventHandler = localDispatch;
                    Framework.FrameworkEventRaised += _frameworkEventHandler;
                }
            }
            else if (_frameworkEventHandler is { } handler)
            {
                Framework.FrameworkEventRaised -= handler;
                _frameworkEventHandler = null;
            }

            #region L o c a l F x
            static void localInclude(MemberInfo declaration, ref HashSet<Enum>? eventIds)
            {
                var declared = _frameworkEventDeclarations.GetOrAdd(declaration, static member => member
                    .GetCustomAttributes<OnePageFrameworkEventAttribute>(inherit: false)
                    .Select(attribute => attribute.EventId)
                    .Distinct()
                    .ToArray());
                if (declared.Length != 0)
                    (eventIds ??= new HashSet<Enum>()).UnionWith(declared);
            }

            void localDispatch(object? sender, EventArgs e)
            {
                if (sender is FrameworkEventSender envelope &&
                    _frameworkEventIds?.Contains(envelope.EventId) == true)
                {
                    OnFrameworkEvent(envelope, e);
                }
            }
            #endregion L o c a l F x
        }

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
                    if (value.IsAuto())
                    {
                        // Auto-generated IDs are not elegible as permanent OPIDs
                        this.ThrowPolicyException(EUDContractPolicy.IdError);
                        return;
                    }
                    else
                    {
                        XOP
                            .WithBoundOPID(value)
                            .SortAttributes<StdOnePageXAttributeName>();
                        if (Equals(XOP.ToOPID(), value))
                        {
                            _onePageId = value;
                            UpdateFrameworkEventSubscription();
                            OnPropertyChanged();
                        }
                    }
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

        public virtual XBoundAttribute XBA
        {
            get
            {
                if (_xba is null)
                {
                    _xba = new XBoundAttribute(
                        name: GetType().ToLowerCaseNameFromUpperCaseCharacters(),
                        tag: this);
                }
                return _xba;
            }
        }
        XBoundAttribute? _xba = null;

        public XElement XOP
        {
            get
            {
                if(_xop is null)
                {
                    _xop = new XElement(nameof(StdOnePageXElementName.xop));
                    _xop.Changed += bootstrapGenesis;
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

        private void bootstrapGenesis(object sender, XObjectChangeEventArgs e)
        {
            if (!Framework.IsSuspendObjectChanges)
            {
                switch (e.ObjectChange)
                {
                    case XObjectChange.Add:
                        XElement? xop = sender as XElement ?? (sender as XAttribute)?.Parent;

                        if (xop is not null)
                        {
                            Enum?
                                opid = xop.ToOPID(),
                                opidBest = xop.ToBestOnePageIdFromTags();
                            if ((opid) is null)
                            {
                                if (opidBest is not null)
                                {
                                    using (xop.SuspendXObjectChanges())
                                    {
                                        // Upgrade to any opid regardless of IsAuto();
                                        xop
                                            .WithBoundOPID(opidBest)
                                            .SortAttributes<StdOnePageXAttributeName>();
                                    }
                                }
                            }
                            else
                            {
                                if (opid.IsAuto())
                                {
                                    if (opidBest?.IsAuto() == false)
                                    {
                                        using (xop.SuspendXObjectChanges())
                                        {
                                            // Upgrade to any opid that is !IsAuto();
                                            xop
                                                .WithBoundOPID(opidBest)
                                                .SortAttributes<StdOnePageXAttributeName>();
                                        }
                                    }
                                }
                                else
                                {   /* G T K */
                                    // Already has canonical, non-auto OPID.
                                }
                            }
                        }
                        break;
                    default:
                        break;
                }
            }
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
                        _xop.Changed -= bootstrapGenesis;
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
                        this.ProvisionPlatformContext(value);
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
        protected virtual bool OnParentChanged(XElement requestedParent, EventArgs e)
        {
            if (requestedParent is null)
            {
                throw new ArgumentNullException(nameof(requestedParent));
            }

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

            // The SDK provider owns auditing; assigned interface implementations need not derive from it.
            (DKL as DualKeyLookup)?.StartOrRestartDLKAuditWDT();

            return true;
        }

        /// <summary>
        /// Retains an assigned provider or lazily discovers an inherited OnePage lookup.
        /// </summary>
        /// <remarks>
        /// Overrides may establish a local lookup scope. Clearing the stored value
        /// permits ancestor discovery on a subsequent read.
        /// </remarks>
        public virtual IOnePageDualKeyLookup? DKL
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
        IOnePageDualKeyLookup? _dkl = null;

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
