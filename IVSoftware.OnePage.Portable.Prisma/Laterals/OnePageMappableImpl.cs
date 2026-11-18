using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Common;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable.Laterals;

public enum OnePageMappableId { Create }

/// <summary>
/// Owns portable identity, lookup admission, and the optional platform lateral.
/// </summary>
/// <remarks>
/// A temporary node may yield to an existing canonical node during admission.
/// The application binding context remains owned by the application.
/// </remarks>
public class OnePageMappableImpl : IOnePagePortableContext
{
    /// <summary>
    /// Creates a provisional identity and discovers its platform counterpart when resources permit.
    /// </summary>
    /// <remarks>
    /// Late admission can cede the temporary node to an existing canonical node.
    /// </remarks>
    public OnePageMappableImpl()
    {
        if (Framework.FrameworkState == OnePageFrameworkState.ResourcesLoaded)
        {
            localCreatePlatformContext();
        }
        OnIdentityInitializing(new InitializingIdentityEventArgs(opid: OPID));
        OnIdentityInitialized(EventArgs.Empty);

        void localCreatePlatformContext()
        {
            var contracts = GetType().GetInterfaces()
                .Where(type => typeof(IOnePageMappable).IsAssignableFrom(type)
                    && type.GetCustomAttribute<OnePageDerivedTypeAttribute>(inherit: false)?.Value != false)
                .ToArray();
            var mostDerived = contracts.Where(type => !contracts.Any(other => other != type && type.IsAssignableFrom(other)))
                .ToArray();
            Type? platformType = null;
            if (mostDerived.Length == 1)
            {
                platformType = Framework.OnePageTypeResolver.ResolveCore(OPID, mostDerived[0],
                    OnePageLateralPreference.PreferUI, this, discoveryAnchor: GetType());
                if (platformType is not null && !typeof(IOnePagePlatformContext).IsAssignableFrom(platformType))
                    platformType = null;
                var activation = new ActivatePlatformTypeEventArgs(this) { BestMatch = platformType };
                platformType = Framework.RaiseEvent(this, activation).BestMatch;
            }
            else
            {
                // Preserve HW's conventional fallback only when no component contract was inferred.
                var activation = new ActivatePlatformTypeEventArgs(this);
                if (mostDerived.Length != 0) activation.BestMatch = null;
                platformType = Framework.RaiseEvent(this, activation).BestMatch;
            }

            if (platformType is null || Framework.FrameworkState != OnePageFrameworkState.ResourcesLoaded) return;
            if (platformType.IsClass && !platformType.IsAbstract && !platformType.ContainsGenericParameters
                && typeof(IOnePagePlatformContext).IsAssignableFrom(platformType)
                && !typeof(IOnePagePortableContext).IsAssignableFrom(platformType)
                && mostDerived.All(contract => contract.IsAssignableFrom(platformType))
                && platformType.GetConstructor(new[] { typeof(IOnePagePortableContext) }) is { } constructor)
            {
                var platform = constructor.Invoke(new object[] { this }) as IOnePagePlatformContext;
                if (platform is not null)
                {
                    PlatformContext = platform;
                }
                else
                {
                    this.ThrowPolicyException(OnePagePolicy.PlatformTypeMustBeConstructible);
                }
            }
            else
            {
                this.ThrowPolicyException(OnePagePolicy.PlatformTypeMustBeConstructible);
            }
        }
    }

    /// <summary>
    /// Adopts the platform lateral that initiated construction without discovering another peer.
    /// </summary>
    public OnePageMappableImpl(IOnePagePlatformContext opui)
    {
        if (opui is not null)
        {
            PlatformContext = opui;
            OnIdentityInitializing(new InitializingIdentityEventArgs(opid: OPID));
            OnIdentityInitialized(EventArgs.Empty);
        }
        else
        {
            this.ThrowPolicyException(OnePagePolicy.LateralsMustShareIdentity);
        }
    }

    /// <summary>
    /// Provides an opportunity to preload OPID and manage identity bindings.
    /// </summary>
    protected virtual void OnIdentityInitializing(InitializingIdentityEventArgs e)
    {
        // {631198BA-B4B9-41CD-B7FC-76939ECF5CD9}
        OPID = e.OPID;
        IdentityInitializing?.Invoke(this, e);
    }

    /// <summary>
    /// Binds the completed identity and its preferred lateral before publishing readiness.
    /// </summary>
    protected virtual void OnIdentityInitialized(EventArgs e)
    {
        XOP.SetBoundOPID(OPID);
        if (PlatformContext is null && !XOP.Attributes().OfType<XBoundAttribute>().Any(attribute => ReferenceEquals(attribute.Tag, this)))
        {
            XOP.SetBoundAttributeValue(this, GetType().ToLowerCaseNameFromUpperCaseCharacters());
        }
        IdentityInitialized?.Invoke(this, e);
    }

    public event EventHandler<InitializingIdentityEventArgs>? IdentityInitializing;
    public event EventHandler? IdentityInitialized;

    /// <summary>
    /// Promotes the temporary identity once while allowing the same declared value to be reaffirmed.
    /// </summary>
    public Enum OPID
    {
        get => _opid;
        set
        {
            if (value is not null)
            {
                if (Equals(_opid, value))
                {
                    // Benign reentry.
                    // Typically, IdentityInitializing affirms the current identity.
                    // {631198BA-B4B9-41CD-B7FC-76939ECF5CD9}
                }
                else if (_opid.IsAuto())
                {
                    var lookup = DKL;
                    if (lookup is null || lookup[value] is null || ReferenceEquals(lookup[value], XOP))
                    {
                        // The attribute validation and replacement rules belong to SetBoundOPID.
                        XOP.SetBoundOPID(value);
                        if (lookup is not null && ReferenceEquals(lookup[_opid], XOP)) lookup[_opid] = null!;
                        _opid = value;
                        OnFrameworkAddedXOP(lookup);
                        OnPropertyChanged();
                    }
                    else
                    {
                        this.ThrowPolicyException(OnePagePolicy.ModelBindingsMustBeAvailable);
                    }
                }
                else
                {
                    this.ThrowPolicyException(OnePagePolicy.IdentityMustRemainImmutable);
                }
            }
            else
            {
                this.ThrowPolicyException(OnePagePolicy.IdentityMustBeBound);
            }
        }
    }
    private Enum _opid = OnePageMappableId.Create.Auto();

    /// <summary>
    /// Preserves the established component spelling for the same foundation-owned identity.
    /// </summary>
    public Enum OnePageId
    {
        get => OPID;
        set => OPID = value;
    }

    /// <summary>
    /// Exposes the provisional node until admission selects its canonical node.
    /// </summary>
    public XElement XOP => _xop;
    private XElement _xop = new XElement(nameof(StdOnePageXElementName.opm));

    private bool IsImmutable =>
        XOP.Parent is not null && // The actual parent in the model, as opposed to PXOP.
        !OPID.IsAuto();

    /// <summary>
    /// Admits or merges this component; an unattached component is self-parented.
    /// </summary>
    public XElement PXOP
    {
        get => _pxop ?? XOP.Parent ?? XOP;
        set
        {
            if (value is not null && (ReferenceEquals(value, _pxop) || ReferenceEquals(value, XOP.Parent)))
            {
                // Reaffirming the current parent is benign.
            }
            else if (value is not null && !IsImmutable && !value.AncestorsAndSelf().Any(node => ReferenceEquals(node, XOP)))
            {
                var currentScope = DKL;
                var prospectiveScope = XOP.To<DualKeyLookup>() ?? value.AncestorOfType<DualKeyLookup>(includeSelf: true);
                if (currentScope is null || ReferenceEquals(currentScope, prospectiveScope))
                {
                    var oldParent = _pxop;
                    _pxop = value;
                    try
                    {
                        OnParentChanged(EventArgs.Empty); // Adds new or merges existing OPID.
                    }
                    catch
                    {
                        _pxop = oldParent;
                        throw;
                    }
                    OnPropertyChanged();
                }
                else
                {
                    this.ThrowPolicyException(OnePagePolicy.LookupScopeMustRemainImmutable);
                }
            }
            else
            {
                this.ThrowPolicyException(OnePagePolicy.IdentityMustRemainImmutable);
            }
        }
    }
    private XElement? _pxop;

    /// <summary>
    /// Reconciles provisional content with an existing canonical identity before lookup registration.
    /// </summary>
    protected virtual void OnParentChanged(EventArgs e)
    {
        if (XOP.To<DualKeyLookup>() is { } ownedScope)
        {
            if (!ReferenceEquals(XOP.Parent, PXOP))
            {
                if (XOP.Parent is not null) XOP.Remove();
                PXOP.Add(XOP);
            }
            OnFrameworkAddedXOP(ownedScope);
            return;
        }
        var scope = PXOP.AncestorOfType<DualKeyLookup>(includeSelf: true);
        var boundTarget = scope?[OPID];
        var matches = PXOP.Elements().Where(node => Equals(node.ToOPID(), OPID)).ToArray();
        if (matches.Length <= 1 && (boundTarget is null || ReferenceEquals(boundTarget, XOP)
            || matches.Any(node => ReferenceEquals(node, boundTarget))))
        {
            if (matches.SingleOrDefault() is { } canonical)
            {
                var previous = _xop;
                _xop = _xop.MergeTo(canonical);
                if (!ReferenceEquals(previous, _xop)) OnPropertyChanged(nameof(XOP));
            }
            else
            {
                if (XOP.Parent is not null) XOP.Remove();
                PXOP.Add(XOP);
            }
            OnFrameworkAddedXOP(null);
        }
        else
        {
            this.ThrowPolicyException(OnePagePolicy.ModelBindingsMustBeAvailable);
        }
    }

    /// <summary>
    /// Uses this node's owned lookup before the nearest containing lookup.
    /// </summary>
    public DualKeyLookup? DKL
    {
        get
        {
            if (XOP.To<DualKeyLookup>() is { } ownedScope && !ReferenceEquals(_dkl, ownedScope))
            {
                if (_ownsLookup)
                {
                    this.ThrowPolicyException(OnePagePolicy.LookupScopeMustRemainImmutable);
                }
                else
                {
                    if (_dkl is not null && ReferenceEquals(_dkl[OPID], XOP)) _dkl[OPID] = null!;
                    _dkl = ownedScope;
                    _ownsLookup = true;
                    OnPropertyChanged();
                }
            }
            else if (_dkl is null)
            {
                _dkl = XOP.AncestorOfType<DualKeyLookup>();
                if (_dkl is not null) OnPropertyChanged();
            }
            return _dkl;
        }
    }
    private DualKeyLookup? _dkl;
    private bool _ownsLookup;

    public IOnePagePortableContext PortableContext => this;

    /// <summary>
    /// Retains the current platform peer and forwards its notifications without stale subscriptions.
    /// </summary>
    public IOnePagePlatformContext? PlatformContext
    {
        get => _platformContext;
        set
        {
            if (value is not null && value.PortableContext is { } owner
                && (!ReferenceEquals(owner, this) || !ReferenceEquals(value.XOP, XOP)))
            {
                this.ThrowPolicyException(OnePagePolicy.LateralsMustShareIdentity);
            }
            else if (ReferenceEquals(_platformContext, value) && value is not null)
            {
                // Benign reentry never duplicates subscriptions.
            }
            else if (value is not null && (value.PortableContext is null || ReferenceEquals(value.PortableContext, this)))
            {
                var bindings = XOP.Attributes().OfType<XBoundAttribute>().Where(attribute =>
                    ReferenceEquals(attribute.Tag, _platformContext) || ReferenceEquals(attribute.Tag, this)).ToArray();
                if (bindings.Length > 1)
                {
                    this.ThrowPolicyException(OnePagePolicy.ModelBindingsMustBeAvailable);
                    return;
                }
                var binding = bindings.SingleOrDefault();
                if (_platformContext is not null) _platformContext.PropertyChanged -= OnPlatformPropertyChanged;
                _platformContext = value;
                _platformContext.PropertyChanged += OnPlatformPropertyChanged;
                if (binding is not null)
                {
                    // Upgrade to UI-forward reference.
                    binding.Tag = value;
                }
                else
                {
                    XOP.SetBoundAttributeValue(value, value.GetType().ToLowerCaseNameFromUpperCaseCharacters());
                }
                OnPropertyChanged();
            }
            else
            {
                this.ThrowPolicyException(OnePagePolicy.LateralsMustShareIdentity);
            }
        }
    }
    private IOnePagePlatformContext? _platformContext;

    private void OnPlatformPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (!_forwardingPlatformChange && e is not PortablePropertyChangedEventArgs)
        {
            _forwardingPlatformChange = true;
            try
            {
                PropertyChanged?.Invoke(sender, new PlatformPropertyChangedEventArgs(e));
            }
            finally
            {
                _forwardingPlatformChange = false;
            }
        }
    }
    private bool _forwardingPlatformChange;

    public event EventHandler? CreateComponent;

    /// <summary>
    /// Raises the existing typed creation event without adding presentation policy.
    /// </summary>
    public virtual T RaiseEvent<T>(object? sender, T e, Enum? stdEventName, out bool handled) where T : EventArgs
    {
        handled = Equals(stdEventName, MappableEventType.CreateComponent) || e is CreateComponentEventArgs;
        if (handled) CreateComponent?.Invoke(sender, e);
        return e;
    }

    public T RaiseEvent<T>(object? sender, T e, Enum? stdEventName) where T : EventArgs => RaiseEvent(sender, e, stdEventName, out _);
    public T RaiseEvent<T>(object? sender, T e) where T : EventArgs => RaiseEvent(sender, e, null, out _);
    public T RaiseEvent<T>(object? sender, T e, out bool handled) where T : EventArgs => RaiseEvent(sender, e, null, out handled);

    /// <summary>
    /// Registers this canonical node in its containing lookup without replacing another identity owner.
    /// </summary>
    public void OnFrameworkAddedXOP(DualKeyLookup? dklScope)
    {
        var lookup = DKL ?? dklScope;
        if (lookup is not null)
        {
            if (lookup[OPID] is null || ReferenceEquals(lookup[OPID], XOP))
            {
                lookup[OPID] = XOP;
            }
            else
            {
                this.ThrowPolicyException(OnePagePolicy.ModelBindingsMustBeAvailable);
            }
        }
    }

    /// <summary>
    /// Binds the portable behavior or its existing platform lateral without duplicating the owner.
    /// </summary>
    protected void BindImplementation()
    {
        var lookup = DKL;
        var implementation = XOP.Attribute(nameof(StdOnePageXAttributeName.opimpl)) as XBoundAttribute;
        if (lookup is not null && (lookup[OPID] is null || ReferenceEquals(lookup[OPID], XOP))
            && (XOP.Attribute(nameof(StdOnePageXAttributeName.opimpl)) is null
                || implementation is not null && IsCurrentLateral(implementation.Tag)))
        {
            foreach (var attribute in XOP.Attributes().OfType<XBoundAttribute>()
                .Where(attribute => IsCurrentLateral(attribute.Tag)
                    && attribute.Name != nameof(StdOnePageXAttributeName.opimpl)).ToArray())
            {
                attribute.Remove();
            }
            lookup[OPID] = XOP;
            XOP.SetBoundAttributeValue((object?)PlatformContext ?? this, StdOnePageXAttributeName.opimpl);
        }
        else
        {
            this.ThrowPolicyException(OnePagePolicy.ModelBindingsMustBeAvailable);
        }

        bool IsCurrentLateral(object? value) =>
            ReferenceEquals(value, this) || PlatformContext is { } platform && ReferenceEquals(value, platform);
    }

    /// <summary>
    /// Publishes an owned change through the same event used for identity and lateral notifications.
    /// </summary>
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        OnPropertyChanged(new PortablePropertyChangedEventArgs(this, propertyName));

    /// <summary>
    /// Preserves the component override point without introducing another notification event.
    /// </summary>
    protected virtual void OnPropertyChanged(PropertyChangedEventArgs e) => OnPropertyChanged(this, e);

    protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) => PropertyChanged?.Invoke(sender, e);

    public event PropertyChangedEventHandler? PropertyChanged;
}
