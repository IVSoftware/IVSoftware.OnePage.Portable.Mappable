using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Policies;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using StdOnePageXElementName = global::IVSoftware.OnePage.Portable.Enums.StdOnePageXElementName;

namespace IVSoftware.OnePage.Portable.StdImpl
{

    /// <summary>
    /// Seeds temporary mappable identities before a declared OPID is assigned.
    /// </summary>
    public enum OnePageMappableId { Create }

    /// <summary>
    /// Coordinates OnePage identity and bindings through explicit construction and admission steps.
    /// </summary>
    /// <remarks>
    /// Reading OnePageId must remain a field read. An earlier Hello World specialization
    /// assigned identity from its getter, allowing an incidental read during construction
    /// to bind an OPID and raise notifications. The initializing hook gives derived classes
    /// an explicit place for those decisions and their observable side effects instead.
    ///
    /// Both constructors establish the optional platform context, call the virtual
    /// OnIdentityInitializing hook, and then call OnIdentityInitialized. These calls
    /// occur inside this base constructor, before the derived constructor body runs.
    /// Derived overrides control this phase; they cannot assume later constructor work
    /// has already completed. Binding and notifications can occur during the phase.
    ///
    /// Identity initialization and canonical XOP admission are separate steps. A component
    /// starts with a provisional node and an auto ID; later admission can transfer its
    /// live bindings to an existing canonical node under the existing merge rules.
    /// See README/identity-and-laterals.md for the construction-order contract and history.
    /// </remarks>
    public class OnePageMappableImpl : IOnePagePortableContext
    {
        /// <summary>
        /// Discovers an optional platform peer, then runs the overridable identity phases.
        /// </summary>
        /// <remarks>
        /// - OPQ eliminates the XOP race conditions by NOT ALLOWING xop args in CTors.
        /// - By late binding XOP, we can cede identity (which is probably temporary
        ///   anyway) to an XOP with an immutable ID, and perform an orderly 
        ///   transfer of existing nodes and attributes to the permanent node.
        /// </remarks>
        public OnePageMappableImpl()
        {
            var e = Framework.OnePageTypeResolver.Resolve(OnePageId, GetType());

            if (e.BestUI is not null)
            {
                if (e.BestUI.GetConstructor([typeof(IOnePagePortableContext)]) is { } ctor)
                {
                    PlatformContext = (IOnePagePlatformContext)ctor.Invoke([this]);
                }
                else
                {
                    this.ThrowPolicyException(EUDContractPolicy.OnDemandFailure);
                    // A handled failure leaves the component portable-only; identity still initializes below.
                }
            }
            else
            {   /* G T K */
                // NOT an error. A platform component is never required.
            }
            OnIdentityInitializing(new InitializingIdentityEventArgs(onePageId: OnePageId));
            OnIdentityInitialized(EventArgs.Empty);
        }

        /// <summary>
        /// Associates the supplied platform peer before running the overridable identity phases.
        /// </summary>
        /// <remarks>
        /// This construction direction skips platform discovery and does not construct
        /// another platform peer. The identity hooks still run inside this constructor.
        /// </remarks>
        public OnePageMappableImpl(IOnePagePlatformContext opui)
        {
            PlatformContext = opui;
            OnIdentityInitializing(new InitializingIdentityEventArgs(onePageId: OnePageId));
            OnIdentityInitialized(EventArgs.Empty);
        }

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

        /// <summary>
        /// Reads the stored OPID without side effects; writes perform the explicit identity transition.
        /// </summary>
        /// <remarks>
        /// Getter invariant: no auto-ID allocation, discovery, XML binding, registration,
        /// or notification. Constructor callbacks and property observers can read identity
        /// while construction is in progress; that observation must not initialize anything.
        ///
        /// Reaffirming the current value is benign. While the stored ID is auto, the setter
        /// can replace it, apply the existing bound-OPID rules, and raise PropertyChanged.
        /// A different value after a declared ID has been selected is a policy violation.
        /// Keep these mutations in the setter and initialization hooks, never the getter.
        /// </remarks>
        public Enum OnePageId
        {
            // A read is observation only. Do not restore lazy identity initialization here.
            get => _onePageId;
            set
            {
                if (Equals(_onePageId, value))
                {
                    // Benign reentry.
                    // Typically, this comes from IdentityInitializing when current identity is affirmed.
                    // {631198BA-B4B9-41CD-B7FC-76939ECF5CD9}
                }
                else if (_onePageId.IsAuto())
                {
#if DEBUG
                    switch (value.ToString())
                    {
                        case "Home":
                            break;
                    }

#endif

                    _onePageId = value;
                    // Do 'not' perform validation here. The attribute validation
                    // and replacement rules are already baked in to this method.
                    XOP.SetBoundOPID(_onePageId);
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
        Enum _onePageId = OnePageMappableId.Create.Auto();


        public XElement XOP
        {
            get => _xop;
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
        XElement _xop = new XElement(nameof(StdOnePageXElementName.opm));
        private bool IsImmutable =>
            XOP.Parent is not null && // i.e. the ACTUAL parent in the model as opposed to PXOP
            !OnePageId.IsAuto();

        /// <summary>
        /// PXOP is 'never null' by design so that 
        /// the AncestorOfType method works even when 
        /// </summary>
        public XElement PXOP
        {
            get => _pxop ?? XOP; // Self-parent until joined.
            set
            {
                if (IsImmutable)
                {
                    this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                    return;
                }
                else
                {
                    if (!Equals(_pxop, value))
                    {
                        var previousParent = _pxop;
                        _pxop = value;
                        if (!OnParentChanged(EventArgs.Empty)) // Adds new or merges existing OPID.
                        {
                            // A handled policy rejection or lookup veto must not announce adoption.
                            _pxop = previousParent;
                            return;
                        }
                        OnPropertyChanged();
                    }
                }
            }
        }
        XElement? _pxop = null;

        /// <summary>
        /// Adopts the requested parent and reports whether canonical-node admission succeeded.
        /// </summary>
        protected virtual bool OnParentChanged(EventArgs e)
        {
            if (PXOP is null)
            {
                Debug.Fail("ADVISORY - First Time BENIGN.");
                // Whoever the parent used to be, isn't anymore.
                XOP.Remove();
            }
            else
            {
                if (PXOP.Elements().SingleOrDefault(_ => Equals(_.ToOPID(), OnePageId)) is { } mergeTo)
                {
                    var merged = _xop.MergeTo(mergeTo);
                    if (!ReferenceEquals(merged, mergeTo)) return false;
                    _xop = merged;
                }
                else
                {
                    // Detach first so Add moves the owned node instead of cloning it.
                    if (XOP.Parent is not null)
                    {
                        XOP.Remove();
                    }
                    PXOP.Add(XOP);
                }
                if (DKL is not null)
                {
                    Debug.Fail("ADVISORY - First Time validate indexing.");
                }
            }
            return true;
        }

        /// <summary>
        /// Immutable once set. Never bind this to XOP.
        /// </summary>
        public DualKeyLookup? DKL
        {
            get
            {
                if (_dkl is null)
                {
                    _dkl = XOP.AncestorOfType<DualKeyLookup>();
                    if (_dkl is not null)
                    {
                        OnPropertyChanged();
                    }
                }
                return _dkl;
            }
        }
        DualKeyLookup? _dkl = null;

        public IOnePagePortableContext PortableContext => this;

        public IOnePagePlatformContext? PlatformContext
        {
            get => _platformContext;
            set
            {
                if (!Equals(_platformContext, value))
                {
                    if (value is null)
                    {
                        this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                        return;
                    }
                    else
                    {
                        // Locate the original binding while the previous platform reference is available.
                        // Reuse that XBA when retagging; a second attribute would duplicate the peer.
                        var xba = XOP.ReverseLookupXBA(this);

                        // Forward only the active platform peer's notifications.
                        if (_platformContext is not null)
                        {
                            _platformContext.PropertyChanged -= OnPlatformPropertyChanged;
                        }
                        _platformContext = value;
                        _platformContext.PropertyChanged += OnPlatformPropertyChanged;

                        if (xba is not null)
                        {
                            if (!ReferenceEquals(xba.Tag, value))
                            {
                                // Upgrade to UI-forward reference.
                                xba.Tag = value;
                            }
                        }
                        else
                        {
                            XOP.SetBoundAttributeValue(
                                value,
                                value.GetType().ToLowerCaseNameFromUpperCaseCharacters());
                        }
                    }
                    OnPropertyChanged();

                }
            }
        }

        IOnePagePlatformContext? _platformContext = default;

        private void OnPlatformPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            PropertyChanged?.Invoke(sender, new PlatformPropertyChangedEventArgs(e));
        }

        /// <summary>
        /// Receives component events explicitly dispatched through this instance's RaiseEvent method.
        /// </summary>
        /// <remarks>
        /// This field event only retains subscribers. It has no legacy OR subscription-time
        /// catch-up or origin-token deferral, and the constructor identity hooks do not raise it.
        /// Instance dispatch is separate from the static Framework event dispatcher.
        /// </remarks>
        public event EventHandler? CreateComponent;

        /// <summary>
        /// Dispatches a recognized component event and returns the original argument instance.
        /// </summary>
        /// <remarks>
        /// The event-name discriminator is checked first, then the argument type. Matching
        /// both invokes the instance event once, preserving the supplied sender and arguments.
        /// Handled means this dispatch route was recognized, even when it has no subscribers.
        /// Unknown events return unchanged with handled false; they are not forwarded to Framework.
        /// </remarks>
        public virtual T RaiseEvent<T>(object? sender, T e, Enum? stdEventName, out bool handled)
            where T : EventArgs

        {
            handled = false;
            switch (stdEventName)
            {
                case MappableEventType.CreateComponent:
                    CreateComponent?.Invoke(sender, e);
                    handled = true;
                    goto breakFromInner;
            }
            switch (e)
            {
                case CreateComponentEventArgs:
                    CreateComponent?.Invoke(sender, e);
                    handled = true;
                    goto breakFromInner;
            }
            breakFromInner:
            return e;
        }

        /// <summary>
        /// PROBATIONARY
        /// </summary>
        public void OnFrameworkAddedXOP(DualKeyLookup? dklScope)
        {
        }

        // This needs to be New otherwise SO.
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            OnPropertyChanged(this, new PortablePropertyChangedEventArgs(this, propertyName));

        protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            PropertyChanged?.Invoke(sender, e);
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
