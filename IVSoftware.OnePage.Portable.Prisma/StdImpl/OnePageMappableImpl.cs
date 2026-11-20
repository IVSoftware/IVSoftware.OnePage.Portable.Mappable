using StdOnePageXElementName = global::IVSoftware.OnePage.Portable.Enums.StdOnePageXElementName;
using IVSoftware.OnePage.Portable.Common;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Policies;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.StdImpl
{
    public class OnePageMappableImpl : IOnePagePortableContext
    {
        /// <summary>
        /// ALL CTors result in XOP == PXOP == Default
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

        public OnePageMappableImpl(IOnePagePlatformContext opui)
        {
            PlatformContext = opui;
            OnIdentityInitializing(new InitializingIdentityEventArgs(onePageId: OnePageId));
            OnIdentityInitialized(EventArgs.Empty);
        }

        /// <summary>
        /// This provides an opportunity to preload OPID
        /// and custom manage the provisioning of XBAs.
        /// </summary>
        protected virtual void OnIdentityInitializing(InitializingIdentityEventArgs e)
        {
            // {631198BA-B4B9-41CD-B7FC-76939ECF5CD9}
            OnePageId = e.OnePageId;
            IdentityInitializing?.Invoke(this, e);
        }

        /// <summary>
        /// This provides an opportunity to preload OPID
        /// and custom manage the provisioning of XBAs.
        /// </summary>
        protected virtual void OnIdentityInitialized(EventArgs e)
        {
            XOP.SetBoundOPID(OnePageId);
            IdentityInitialized?.Invoke(this, EventArgs.Empty);
        }
        public event EventHandler<InitializingIdentityEventArgs>? IdentityInitializing;
        public event EventHandler? IdentityInitialized;
        public Enum OnePageId
        {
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
                        // Forward only the active platform peer's notifications.
                        if (_platformContext is not null)
                        {
                            _platformContext.PropertyChanged -= OnPlatformPropertyChanged;
                        }
                        _platformContext = value;
                        _platformContext.PropertyChanged += OnPlatformPropertyChanged;

                        if (XOP.ReverseLookupXBA(this) is { } xba)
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

        public event EventHandler? CreateComponent;

        /// <summary>
        /// Fluent event raise.
        /// </summary>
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
