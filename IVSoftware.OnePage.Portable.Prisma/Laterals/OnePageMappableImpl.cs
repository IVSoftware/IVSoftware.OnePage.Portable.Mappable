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
/// Supplies HW's portable identity, late model admission, and optional platform lateral.
/// </summary>
/// <remarks>
/// A temporary node may yield to an existing canonical node during admission.
/// The application binding context remains owned by the application.
/// </remarks>
public class OnePageMappableImpl : IOnePagePortableContext
{
    /// <summary>
    /// Creates a provisional identity and discovers its optional platform counterpart.
    /// </summary>
    /// <remarks>
    /// - HW eliminates XOP races by not accepting xop constructor arguments.
    /// - Late admission can cede a temporary node to an existing canonical node.
    /// </remarks>
    public OnePageMappableImpl()
    {
        var e = Framework.RaiseEvent(this, new ActivatePlatformTypeEventArgs(this));
        if (e.BestMatch is { } platformType)
        {
            if (platformType.IsClass && !platformType.IsAbstract && !platformType.ContainsGenericParameters
                && typeof(IOnePagePlatformContext).IsAssignableFrom(platformType)
                && platformType.GetConstructor(new[] { typeof(IOnePagePortableContext) }) is { } constructor)
            {
                PlatformContext = (IOnePagePlatformContext)constructor.Invoke(new object[] { this });
            }
            else
            {
                this.ThrowPolicyException(OnePagePolicy.PlatformTypeMustBeConstructible);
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
    /// Adopts the platform lateral that initiated construction without discovering another peer.
    /// </summary>
    public OnePageMappableImpl(IOnePagePlatformContext opui)
    {
        if (opui is not null)
        {
            PlatformContext = opui;
            OnIdentityInitializing(new InitializingIdentityEventArgs(onePageId: OnePageId));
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
        OnePageId = e.OnePageId;
        IdentityInitializing?.Invoke(this, e);
    }

    /// <summary>
    /// Binds the completed identity and its preferred lateral before publishing readiness.
    /// </summary>
    protected virtual void OnIdentityInitialized(EventArgs e)
    {
        XOP.SetBoundOPID(OnePageId);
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
    public Enum OnePageId
    {
        get => _onePageId;
        set
        {
            if (value is not null)
            {
                if (Equals(_onePageId, value))
                {
                    // Benign reentry.
                    // Typically, IdentityInitializing affirms the current identity.
                    // {631198BA-B4B9-41CD-B7FC-76939ECF5CD9}
                }
                else if (_onePageId.IsAuto())
                {
                    var lookup = DKL;
                    if (lookup is null || lookup[value] is null || ReferenceEquals(lookup[value], XOP))
                    {
                        // The attribute validation and replacement rules belong to SetBoundOPID.
                        XOP.SetBoundOPID(value);
                        if (lookup is not null && ReferenceEquals(lookup[_onePageId], XOP)) lookup[_onePageId] = null!;
                        _onePageId = value;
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
    private Enum _onePageId = OnePageMappableId.Create.Auto();

    /// <summary>
    /// Exposes the provisional node until admission selects its canonical node.
    /// </summary>
    public XElement XOP => _xop;
    private XElement _xop = new XElement(nameof(StdOnePageXElementName.opm));

    private bool IsImmutable =>
        XOP.Parent is not null && // The actual parent in the model, as opposed to PXOP.
        !OnePageId.IsAuto();

    /// <summary>
    /// Admits or merges this component; an unattached component is self-parented.
    /// </summary>
    public XElement PXOP
    {
        get => _pxop ?? XOP; // Self-parent until joined.
        set
        {
            if (value is not null && (ReferenceEquals(value, _pxop) || ReferenceEquals(value, XOP.Parent)))
            {
                // Reaffirming the current parent is benign.
            }
            else if (value is not null && !IsImmutable && !value.AncestorsAndSelf().Any(node => ReferenceEquals(node, XOP)))
            {
                var prospectiveScope = value.AncestorOfType<DualKeyLookup>(includeSelf: true);
                if (_dkl is null || ReferenceEquals(_dkl, prospectiveScope))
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
        var scope = PXOP.AncestorOfType<DualKeyLookup>(includeSelf: true);
        var boundTarget = scope?[OnePageId];
        var matches = PXOP.Elements().Where(node => Equals(node.ToOPID(), OnePageId)).ToArray();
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
    /// Shares the nearest containing XBoundObject lookup after admission.
    /// </summary>
    public DualKeyLookup? DKL
    {
        get
        {
            if (_dkl is null)
            {
                _dkl = XOP.AncestorOfType<DualKeyLookup>();
                if (_dkl is not null) OnPropertyChanged();
            }
            return _dkl;
        }
    }
    private DualKeyLookup? _dkl;

    public IOnePagePortableContext PortableContext => this;

    /// <summary>
    /// Retains the current platform peer and forwards its notifications without stale subscriptions.
    /// </summary>
    public IOnePagePlatformContext? PlatformContext
    {
        get => _platformContext;
        set
        {
            if (ReferenceEquals(_platformContext, value))
            {
                // Benign reentry never duplicates subscriptions.
            }
            else if (value is not null && (value.PortableContext is null || ReferenceEquals(value.PortableContext, this)))
            {
                var binding = XOP.Attributes().OfType<XBoundAttribute>().SingleOrDefault(attribute =>
                    ReferenceEquals(attribute.Tag, _platformContext) || ReferenceEquals(attribute.Tag, this));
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
        var lookup = dklScope ?? DKL;
        if (lookup is not null)
        {
            if (lookup[OnePageId] is null || ReferenceEquals(lookup[OnePageId], XOP))
            {
                lookup[OnePageId] = XOP;
            }
            else
            {
                this.ThrowPolicyException(OnePagePolicy.ModelBindingsMustBeAvailable);
            }
        }
    }

    // This needs to be new in platform-derived classes otherwise it recurses into the platform member.
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        OnPropertyChanged(this, new PortablePropertyChangedEventArgs(this, propertyName));

    protected virtual void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) => PropertyChanged?.Invoke(sender, e);

    public event PropertyChangedEventHandler? PropertyChanged;
}
