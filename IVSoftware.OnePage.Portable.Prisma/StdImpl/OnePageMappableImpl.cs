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
    public class OnePageMappableImpl : IOnePageMappable
    {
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
                }
                else if (_onePageId.IsAuto())
                {
                    if (value.IsAuto())
                    {
                        // Auto-generated IDs are not elegible as permanent OPIDs
                        this.ThrowPolicyException(EUDContractPolicy.IdError);
                        return;
                    }
                    else
                    {
                        XOP.SetBoundOPID(value);
                        if (Equals(XOP.ToOPID(), value))
                        {
                            _onePageId = value;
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
                if (ReferenceEquals(PXOP, value))
                {
                    // Benign reentry.
                }
                else if (XOP.ToOPID() is not { } opid ||
                         opid.GetType().Name.IndexOf("Reserved", StringComparison.OrdinalIgnoreCase) >= 0)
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
                    var previousParent = _pxop;
                    _pxop = value;

                    if (!OnParentChanged(EventArgs.Empty))
                    {
                        _pxop = previousParent;
                        return;
                    }

                    OnPropertyChanged();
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
