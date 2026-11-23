using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.OnePage.Portable.Policies;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using StdOnePageXElementName = global::IVSoftware.OnePage.Portable.Enums.StdOnePageXElementName;

namespace IVSoftware.OnePage.Portable.StdImpl
{

    /// <summary>
    /// Seeds temporary mappable identities before a declared OPID is assigned.
    /// </summary>
    public enum OnePageMappableId { Create }

    [JsonObject(MemberSerialization.OptIn), Agent(AgentGuidance.ExplicitApproval)]
    public class OnePageMappableImpl 
        : IOnePageMappable
        , IOnePagePortableContext
        , IOnePageLateral
    {
        /// <summary>
        /// Discovers the platform peer during portable-first construction.
        /// </summary>
        public OnePageMappableImpl() : this(null) { }

        /// <summary>
        /// Retains the supplied platform peer or discovers one during construction.
        /// </summary>
        public OnePageMappableImpl(IOnePagePlatformContext? platformContext)
        {
            if (platformContext is null &&
                Framework.OnePageTypeResolver.Resolve(OnePageId, GetType()).BestUI is { } platformType)
            {
                if(platformType.GetConstructor([typeof(IOnePagePortableContext)]) is { } ctor)
                {
                    platformContext = (IOnePagePlatformContext)ctor.Invoke([this]);
                }
                else
                {
                    this.ThrowHard<MissingMethodException>(
                        $"{platformType.FullName} requires a public constructor accepting IOnePagePortableContext.");
                }
            }

            // A headless Impl is valid when discovery finds no platform type.
            PlatformContext = platformContext;

            PropertyChanged += (sender, eUnk) =>
            {
                if (eUnk is PortablePropertyChangedEventArgs e)
                {
                    _platformContext?.OnPortablePropertyChanged(sender, e);
                }
            };
        }

        [JsonProperty]
        public Enum OnePageId
        {
            // A read is observation only. Do not restore lazy identity initialization here.
            get => _onePageId;

            private set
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
        /// Special access for lateral management.
        /// </summary>
        IOnePagePortableContext? IOnePageLateral.PortableContext 
        {
            get => PortableContext;
            [Careful("Explicit call only")]
            set
            {
                this.ThrowHard<NullReferenceException>($"{nameof(PortableContext)} cannot be set.");
            }
        }

        public IOnePagePortableContext PortableContext => this;

        /// <summary>
        /// Special access for lateral management.
        /// </summary>
        IOnePagePlatformContext? IOnePageLateral.PlatformContext
        { 
            get => PlatformContext; 
            set => PlatformContext = value; 
        }

        public IOnePagePlatformContext? PlatformContext
        {
            get => _platformContext;

            [Careful("Explicit call only")]
            private set
            {
                if (!Equals(_platformContext, value))
                {
                    _platformContext?.PropertyChanged -= OnPropertyChanged;
                    _platformContext = value;

                    // Property change interop
                    if(_platformContext is { } pci)
                    {
                        pci.PropertyChanged += OnPropertyChanged;
                    }
                    OnPropertyChanged();
                }
            }
        }
        IOnePagePlatformContext? _platformContext = default;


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

            DKL?.StartOrRestartDLKAuditWDT();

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
        public event EventHandler? CreateComponent;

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
        /// Raises a portable-origin notification unless a derived class supplies its own origin policy.
        /// </summary>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            OnPropertyChanged(this, new PropertyChangedEventArgs(propertyName));

        protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs eUnk)
        {
            switch (eUnk)
            {
                case PortablePropertyChangedEventArgs:
                    break;
                case PlatformPropertyChangedEventArgs e:
                    PropertyChanged?.Invoke(sender, e);
                    break;
                default:
                    PropertyChanged?.Invoke(sender, new PortablePropertyChangedEventArgs(this, eUnk));
                    break;
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
