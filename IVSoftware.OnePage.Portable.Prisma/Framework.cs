using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Common;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable;

/// <summary>
/// Owns the process-lifetime portable root and low-level lateral activation events.
/// </summary>
public static partial class Framework
{
    static Framework() => Model.Changed += OnModelChanged;

    /// <summary>
    /// Returns the same root before configuration, during presentation, and across sleep and resume.
    /// </summary>
    public static XElement Model { get; } = new XElement("model");

    /// <summary>
    /// Installs the graph built by XBoundObject while retaining the published root and actual bound nodes.
    /// </summary>
    public static void CopyModel(XElement configuration)
    {
        lock (_configurationGate)
        {
            if (ReferenceEquals(configuration, Model))
            {
                // The canonical root is already the configured destination.
            }
            else if (!_configured && configuration is not null
                && configuration.To<Type>() is { IsEnum: true } && configuration.Has<DualKeyLookup>()
                && configuration.Attributes().All(attribute => Model.Attribute(attribute.Name) is null))
            {
                foreach (var attribute in configuration.Attributes().ToArray())
                {
                    attribute.Remove();
                    Model.Add(attribute);
                }
                foreach (var node in configuration.Nodes().ToArray())
                {
                    node.Remove();
                    Model.Add(node);
                }
                _configured = true;
            }
            else
            {
                typeof(Framework).ThrowPolicyException(OnePagePolicy.ConfigurationMustBeCompleteAndUnique);
            }
        }
    }
    private static readonly object _configurationGate = new object();
    private static bool _configured;

    public static T RaiseEvent<T>(T e, string? eventName = null) where T : EventArgs => RaiseEvent(nameof(Framework), e, eventName);

    public static T RaiseEvent<T>(object sender, T e, string? eventName = null) where T : EventArgs
    {
        if (e is ActivatePlatformTypeEventArgs activation) ActivatePlatformType?.Invoke(sender, activation);
        if (e is PreviewTypeEventArgs preview) PreviewType?.Invoke(sender, preview);
        if (e is PropertyChangedEventArgs propertyChanged) PropertyChanged?.Invoke(sender, propertyChanged);
        FrameworkEventRaised?.Invoke(sender, e);
        return e;
    }

    public static event EventHandler? FrameworkEventRaised;
    public static event EventHandler<ActivatePlatformTypeEventArgs>? ActivatePlatformType;

    /// <summary>
    /// Lets the application refine or veto resolutions from every resolver instance before construction.
    /// </summary>
    public static event EventHandler<PreviewTypeEventArgs>? PreviewType;

    /// <summary>
    /// Notifies subscribers when a process-wide framework property changes.
    /// </summary>
    public static event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Allocates temporary enum values independently of any presentation owner.
    /// </summary>
    public static uint GetAutoIncrementUINT() => unchecked((uint)(Interlocked.Increment(ref _autoIncrementIdValue) - 1));
    private static int _autoIncrementIdValue = 0x10000000;

    public static OnePageAutoIncrementId GetAutoIncrementOPID() => (OnePageAutoIncrementId)GetAutoIncrementUINT();
    public static XElement XOPInvalid() => new XElement("invalid", "OBJECT IS INITIALIZING");
    public static XElement XOPAuto(Enum? stdName = null) => new XElement(stdName?.ToString() ?? "tbd").WithBoundOPID(GetAutoIncrementOPID());
    public static XElement XOPAuto(Type type) => new XElement(type.ToLowerCaseNameFromUpperCaseCharacters()).WithBoundOPID(GetAutoIncrementOPID());

    private static void OnModelChanged(object? sender, XObjectChangeEventArgs e)
    {
        if (e.ObjectChange == XObjectChange.Add)
        {
            IEnumerable<IOnePageMappable> participants = Array.Empty<IOnePageMappable>();
            if (sender is XElement element)
            {
                participants = element.DescendantsAndSelf().SelectMany(node => node.Attributes().OfType<XBoundAttribute>())
                    .Select(attribute => attribute.Tag).OfType<IOnePageMappable>().ToArray();
            }
            else if (sender is XBoundAttribute { Tag: IOnePageMappable boundParticipant })
            {
                participants = new[] { boundParticipant };
            }
            foreach (var participant in participants) participant.OnFrameworkAddedXOP(null);
        }
    }

    /// <summary>
    /// Publishes framework property changes through the existing static event dispatcher.
    /// </summary>
    private static void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        RaiseEvent(typeof(Framework), new PropertyChangedEventArgs(propertyName));

    public static OnePageFrameworkState FrameworkState
    {
        get => _frameworkState;
        set
        {
            if (!Equals(_frameworkState, value))
            {
                _frameworkState = value;
                OnPropertyChanged();
            }
        }
    }
    static OnePageFrameworkState _frameworkState = default;
}
