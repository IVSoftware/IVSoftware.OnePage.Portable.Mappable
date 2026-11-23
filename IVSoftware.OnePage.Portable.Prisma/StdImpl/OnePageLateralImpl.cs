using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Policies;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.StdImpl
{

#if false
    enum LateralRole
    {
        Undefined,
        Portable,
        Platform,
    }

    /// <summary>
    /// Connects portable and platform endpoints around one shared mappable owner.
    /// </summary>
    public class OnePageLateralImpl : IOnePageLateral
    {
        /// <summary>
        /// Creates the shared owner and discovers an optional counterpart before initializing identity.
        /// </summary>
        public OnePageLateralImpl() : this(new OnePageMappableImpl(), null, null, true) { }

        /// <summary>
        /// Retains an explicitly supplied owner without discovering a counterpart.
        /// </summary>
        public OnePageLateralImpl(OnePageMappableImpl mappableContext)
            : this(mappableContext, null, null, false) { }

        /// <summary>
        /// Adopts the platform endpoint's owner and completes the pair without discovery.
        /// </summary>
        public OnePageLateralImpl(IOnePagePlatformContext opui)
            : this(GetMappableContext(opui), null, opui, false) { }

        /// <summary>
        /// Adopts the portable endpoint's owner and completes the pair without discovery.
        /// </summary>
        public OnePageLateralImpl(IOnePagePortableContext opimpl)
            : this(GetMappableContext(opimpl), opimpl, null, false) { }

        private OnePageLateralImpl(
            OnePageMappableImpl mappableContext,
            IOnePagePortableContext? portable,
            IOnePagePlatformContext? platform,
            bool discover)
        {
            MappableContext = mappableContext ?? throw new ArgumentNullException(nameof(mappableContext));
            MappableContext.PropertyChanged += OnMappablePropertyChanged;

            if (portable is not null) PrivatePortableContext = portable;
            if (platform is not null) PrivatePlatformContext = platform;

            if (discover && LateralRole != LateralRole.Undefined)
            {
                var e = Framework.OnePageTypeResolver.Resolve(OnePageId, GetType());
                var peerType = LateralRole == LateralRole.Portable ? e.BestUI : e.BestImpl;
                var constructorContract = LateralRole == LateralRole.Portable
                    ? typeof(IOnePagePortableContext)
                    : typeof(IOnePagePlatformContext);

                // No counterpart is normal. A supplied counterpart always skips discovery.
                if (peerType is not null)
                {
                    if (peerType.GetConstructor([constructorContract]) is { } ctor)
                    {
                        if (LateralRole == LateralRole.Portable)
                            PrivatePlatformContext = (IOnePagePlatformContext)ctor.Invoke([this]);
                        else
                            PrivatePortableContext = (IOnePagePortableContext)ctor.Invoke([this]);
                    }
                    else
                    {
                        this.ThrowPolicyException(EUDContractPolicy.OnDemandFailure);
                    }
                }
            }
            OnIdentityInitializing(new InitializingIdentityEventArgs(onePageId: OnePageId));
            OnIdentityInitialized(EventArgs.Empty);
        }

        /// <summary>
        /// The pair's single identity and model owner, retained unchanged for this endpoint's lifetime.
        /// </summary>
        public OnePageMappableImpl MappableContext { get; }

        public Enum OnePageId
        {
            get => MappableContext.OnePageId;
            set => MappableContext.OnePageId = value;
        }

        public XElement XOP => MappableContext.XOP;

        public XElement PXOP
        {
            get => MappableContext.PXOP;
            set => MappableContext.PXOP = value;
        }

        public DualKeyLookup? DKL => MappableContext.DKL;

        public event EventHandler? CreateComponent
        {
            add => MappableContext.CreateComponent += value;
            remove => MappableContext.CreateComponent -= value;
        }

        public virtual T RaiseEvent<T>(object? sender, T e, Enum? stdEventName, out bool handled)
            where T : EventArgs
            => MappableContext.RaiseEvent(sender, e, stdEventName, out handled);

        private static OnePageMappableImpl GetMappableContext(IOnePagePortableContext portable)
        {
            if (portable is null) throw new ArgumentNullException(nameof(portable));
            if (portable is OnePageLateralImpl lateral) return lateral.MappableContext;
            if (portable is OnePageMappableImpl mappable) return mappable;
            throw new ArgumentException("Supply the shared mappable owner explicitly for this adapter.", nameof(portable));
        }

        private static OnePageMappableImpl GetMappableContext(IOnePagePlatformContext platform)
        {
            if (platform is null) throw new ArgumentNullException(nameof(platform));
            if (platform is OnePageLateralImpl lateral) return lateral.MappableContext;
            // A native adapter can construct its first portable endpoint before it has an owner.
            return platform.PortableContext is { } portable
                ? GetMappableContext(portable)
                : new OnePageMappableImpl();
        }

        public IOnePagePortableContext? PortableContext => PrivatePortableContext;

        public IOnePagePortableContext? PrivatePortableContext
        {
            get => LateralRole == LateralRole.Portable ? (IOnePagePortableContext)this : _portableContext;
            protected set
            {
                if (ReferenceEquals(PrivatePortableContext, value)) return;
                if (LateralRole != LateralRole.Platform || value is null || _portableContext is not null ||
                    (value is OnePageLateralImpl lateral && !ReferenceEquals(lateral.MappableContext, MappableContext)) ||
                    !ReferenceEquals(value.XOP, XOP))
                {
                    this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                    return;
                }

                // Store first: reciprocal assignment terminates at the reference-equality check.
                _portableContext = value;
                // The portable endpoint relays owner notifications; do not observe them twice.
                MappableContext.PropertyChanged -= OnMappablePropertyChanged;
                StartPortableNotifications();
                ((IOnePageLateral)value).PlatformContext = (IOnePagePlatformContext)this;
                OnPropertyChanged(nameof(PortableContext));
            }
        }
        IOnePagePortableContext? _portableContext = default;

        public IOnePagePlatformContext? PlatformContext => PrivatePlatformContext;

        IOnePagePlatformContext? IOnePageLateral.PlatformContext
        {
            get => PrivatePlatformContext;
            set => PrivatePlatformContext = value;
        }

        private IOnePagePlatformContext? PrivatePlatformContext
        {
            get => LateralRole == LateralRole.Platform ? (IOnePagePlatformContext)this : _platformContext;
            set
            {
                if (ReferenceEquals(PrivatePlatformContext, value)) return;
                if (LateralRole != LateralRole.Portable || value is null ||
                    (value.PortableContext is { } current && !ReferenceEquals(current, this)) ||
                    (value is OnePageLateralImpl lateral && !ReferenceEquals(lateral.MappableContext, MappableContext)))
                {
                    this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                    return;
                }

                // Capture the original binding before replacing the reference used by reverse lookup.
                var xba = XOP.ReverseLookupXBA(this)
                    ?? XOP.ReverseLookupXBA(MappableContext)
                    ?? XOP.ReverseLookupXBA(value);
                if (_platformContext is not null)
                    _platformContext.PropertyChanged -= OnPlatformPropertyChanged;
                if (_platformContext is OnePageLateralImpl retired)
                    retired.StopPortableNotifications();

                _platformContext = value;
                _platformContext.PropertyChanged += OnPlatformPropertyChanged;
                if (xba is not null)
                    xba.Tag = value;
                else
                    XOP.SetBoundAttributeValue(value, value.GetType().ToLowerCaseNameFromUpperCaseCharacters());

                ((IOnePageLateral)value).PortableContext = (IOnePagePortableContext)this;
                if (value is OnePageLateralImpl attached) attached.StartPortableNotifications();
                OnPropertyChanged(nameof(PlatformContext));
            }
        }

        IOnePagePortableContext? IOnePageLateral.PortableContext
        {
            get => PrivatePortableContext;
            set => PrivatePortableContext = value;
        }

        IOnePagePlatformContext? _platformContext = default;

        private void StartPortableNotifications()
        {
            if (!_listeningToPortable && _portableContext is not null)
            {
                _portableContext.PropertyChanged += OnPortablePropertyChanged;
                _listeningToPortable = true;
            }
        }

        private void StopPortableNotifications()
        {
            if (_listeningToPortable && _portableContext is not null)
            {
                _portableContext.PropertyChanged -= OnPortablePropertyChanged;
                _listeningToPortable = false;
            }
        }
        private bool _listeningToPortable;


        /// <summary>
        /// Lets a derived class preload its OPID and arrange bound collaborators at an explicit phase.
        /// </summary>
        /// <remarks>
        /// Set e.OnePageId before calling base to supply the identity consumed by this
        /// implementation. This base step assigns the component property, which can
        /// bind the OPID and notify, and then raises IdentityInitializing.
        ///
        /// A derived override can also deliberately assign OnePageId after base returns,
        /// as the legacy ContentDeckManager does. Its choice then occurs after the base
        /// event but before the constructor advances to OnIdentityInitialized.
        ///
        /// Changes to e.OnePageId after this base assignment are not automatically
        /// consumed again. Keep initialization out of the OnePageId getter; do not make
        /// a property read responsible for entering this phase or provisioning an XBA.
        /// </remarks>
        protected virtual void OnIdentityInitializing(InitializingIdentityEventArgs e)
        {
            // {631198BA-B4B9-41CD-B7FC-76939ECF5CD9}
            OnePageId = e.OnePageId;
            IdentityInitializing?.Invoke(this, e);
        }

        /// <summary>
        /// Ensures the chosen OPID is bound under the existing identity rules before notifying completion.
        /// </summary>
        /// <remarks>
        /// This is called after the initializing override returns. It is not the first
        /// possible binding: both PlatformContext and the OnePageId setter can bind earlier.
        /// Completion describes this base identity step, not derived-constructor completion,
        /// full platform readiness, or admission into the canonical model.
        /// </remarks>
        protected virtual void OnIdentityInitialized(EventArgs e)
        {
            XOP.SetBoundOPID(OnePageId);
            IdentityInitialized?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Reports the base initializing step after it has applied the supplied identity proposal.
        /// </summary>
        /// <remarks>
        /// Raised during construction. Ordinary subscriptions made after construction
        /// cannot observe that first raise. Editing the event argument alone does not
        /// change the identity already applied by this base step.
        /// </remarks>
        public event EventHandler<InitializingIdentityEventArgs>? IdentityInitializing;

        /// <summary>
        /// Reports completion of the base identity-binding step during construction.
        /// </summary>
        /// <remarks>
        /// The derived constructor body has not run yet. This notification does not
        /// establish full object readiness or completion of canonical model admission.
        /// </remarks>
        public event EventHandler? IdentityInitialized;

        private LateralRole LateralRole
        {
            get
            {
                if (_lateralRole is null)
                {
                    if (this is IOnePagePortableContext)
                    {
                        _lateralRole = LateralRole.Portable;
                    }
                    else if (this is IOnePagePlatformContext)
                    {
                        _lateralRole = LateralRole.Platform;
                    }
                    else
                    {
                        _lateralRole = LateralRole.Undefined;
                    }
                }
                return _lateralRole.Value;
            }
        }
        private LateralRole? _lateralRole = null;


        /// <summary>
        /// Publishes a platform-origin notification using the active platform peer as sender when available.
        /// </summary>
        void IOnePageLateral.RaisePortablePropertyChanged(PlatformPropertyChangedEventArgs e)
            => OnPlatformPropertyChanged(PlatformContext ?? (object)this, e);

        private void OnMappablePropertyChanged(object? sender, PropertyChangedEventArgs e)
            => OnPropertyChanged(sender, e);

        /// <summary>
        /// Preserves portable origin while suppressing platform echoes and synchronous reentry for the same property.
        /// </summary>
        private void OnPortablePropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e is PlatformPropertyChangedEventArgs || !_forwardingPortableProperties.Add(e.PropertyName))
                return;

            try
            {
                OnPropertyChanged(sender, e as PortablePropertyChangedEventArgs ?? new PortablePropertyChangedEventArgs(sender, e.PropertyName));
            }
            finally
            {
                _forwardingPortableProperties.Remove(e.PropertyName);
            }
        }
        private readonly HashSet<string?> _forwardingPortableProperties = new();

        /// <summary>
        /// Preserves platform origin while suppressing portable echoes and synchronous reentry for the same property.
        /// </summary>
        private void OnPlatformPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e is PortablePropertyChangedEventArgs || !_forwardingPlatformProperties.Add(e.PropertyName))
            {
                return;
            }

            try
            {
                OnPropertyChanged(sender, e as PlatformPropertyChangedEventArgs ?? new PlatformPropertyChangedEventArgs(e));
            }
            finally
            {
                _forwardingPlatformProperties.Remove(e.PropertyName);
            }
        }
        private readonly HashSet<string?> _forwardingPlatformProperties = new();

        /// <summary>
        /// Marks local notifications by lateral role before entering the shared notification pipeline.
        /// </summary>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            switch (LateralRole)
            {
                case LateralRole.Undefined:
                    OnPropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                    break;
                case LateralRole.Portable:
                    OnPropertyChanged(this, new PortablePropertyChangedEventArgs(this, propertyName));
                    break;
                case LateralRole.Platform:
                    OnPropertyChanged(this, new PlatformPropertyChangedEventArgs(new PropertyChangedEventArgs(propertyName)));
                    break;
                default:
                    this.ThrowHard<NotSupportedException>($"The {LateralRole.ToFullKey()} case is not supported.");
                    break;
            }
        }

        protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
            => PropertyChanged?.Invoke(sender, e);

        public event PropertyChangedEventHandler? PropertyChanged;
    }

#endif
}
