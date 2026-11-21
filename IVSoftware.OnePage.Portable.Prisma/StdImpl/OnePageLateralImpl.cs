using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Policies;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace IVSoftware.OnePage.Portable.StdImpl
{
    public class OnePageLateralImpl 
        : OnePageMappableImpl
        , IOnePageLateral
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
        public OnePageLateralImpl()
        {
            var e = Framework.OnePageTypeResolver.Resolve(OnePageId, GetType());

            if (e.BestUI is not null)
            {
                if (e.BestUI.GetConstructor([typeof(IOnePagePortableContext)]) is { } ctor)
                {
                    PrivatePlatformContext = (IOnePagePlatformContext)ctor.Invoke([this]);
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
        public OnePageLateralImpl(IOnePagePlatformContext opui)
        {
            PrivatePlatformContext = opui;
            OnIdentityInitializing(new InitializingIdentityEventArgs(onePageId: OnePageId));
            OnIdentityInitialized(EventArgs.Empty);
        }
        public IOnePagePortableContext? PortableContext => PrivatePortableContext;

        public IOnePagePortableContext? PrivatePortableContext
        {
            get => _portableContext;
            protected set
            {
                if (!Equals(_portableContext, value))
                {
                    _portableContext = value;
                    OnPropertyChanged();
                }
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

        IOnePagePortableContext? IOnePageLateral.PortableContext { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        IOnePagePlatformContext? _platformContext = default;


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


        private void OnPlatformPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            throw new NotImplementedException("ToDo");
        }

        void IOnePageLateral.RaisePortablePropertyChanged(PlatformPropertyChangedEventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
