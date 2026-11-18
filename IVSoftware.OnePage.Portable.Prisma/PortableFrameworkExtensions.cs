using System.Reflection;
using System.Threading;
using System.Xml.Linq;
using IVSoftware.OnePage.Portable.Common;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace IVSoftware.OnePage.Portable;

/// <summary>
/// Preserves the HW identity and canonical-node operations without presentation ownership.
/// </summary>
public static class PortableFrameworkExtensions
{
    /// <summary>
    /// Supplies a placeholder node when the receiver is null.
    /// </summary>
    public static XElement NotNull(this XElement? node, Enum? stdNameIfNull = null) =>
        node ?? new XElement(stdNameIfNull?.ToString() ?? nameof(StdOnePageXElementName.tbd));

    public static XElement NotNull(this XElement? node, string nameIfNull) => node ?? new XElement(nameIfNull);

    /// <summary>
    /// Allocates a process-unique temporary identity while retaining the declaring enum type.
    /// </summary>
    public static Enum Auto<T>(this T value, uint? testValue = null) where T : Enum =>
        (T)Enum.ToObject(typeof(T), testValue ?? Framework.GetAutoIncrementUINT());

    /// <summary>
    /// Identifies HW's numeric temporary enum values.
    /// </summary>
    public static bool IsAuto(this object? value) => value is Enum identity && uint.TryParse(identity.ToString(), out _);

    public static bool IsAuto<T>(this T value) where T : struct, Enum => IsAuto((object)value);

    /// <summary>
    /// Binds an enum identity, allowing a temporary identity to be promoted once.
    /// </summary>
    public static XElement WithBoundOPID(this XElement? node, Enum opid, bool includeText = false)
    {
        node = node.NotNull();
        if (opid is not null)
        {
            if (node.ToOPID(out var attribute) is { } existing)
            {
                if (Equals(opid, existing))
                {
                    // This is reentry by design - a way to ensure that
                    // evolving laterals are assigned the correct opid.
                }
                else if (opid.IsAuto())
                {
                    // A preset can be used elsewhere under a unique autogen alias.
                }
                else if (existing.IsAuto())
                {
                    // This is a common replace scenario when a mutable id changes.
                    attribute!.Tag = opid;
                    attribute.Value = $"[{opid.ToFullKey()}]";
                }
                else
                {
                    node.ThrowPolicyException(OnePagePolicy.IdentityMustRemainImmutable);
                }
            }
            else if (node.Attribute(nameof(StdOnePageXAttributeName.opid)) is null)
            {
                if (includeText) node.SetAttributeValue("text", opid.ToString());
                node.SetBoundAttributeValue(opid, nameof(StdOnePageXAttributeName.opid), $"[{opid.ToFullKey()}]");
            }
            else
            {
                node.ThrowPolicyException(OnePagePolicy.IdentityMustBeBound);
            }
        }
        else
        {
            node.ThrowPolicyException(OnePagePolicy.IdentityMustBeBound);
        }
        return node;
    }

    public static void SetBoundOPID(this XElement node, Enum opid, bool includeText = false)
    {
        if (node is not null)
        {
            node.WithBoundOPID(opid, includeText);
        }
        else
        {
            node.ThrowPolicyException(OnePagePolicy.IdentityMustBeBound);
        }
    }

    /// <summary>
    /// Reads the actual bound identity, independently of its display text.
    /// </summary>
    public static Enum? ToOPID(this XElement? node, out XBoundAttribute? attribute, bool @throw = false)
    {
        attribute = node?.Attribute(nameof(StdOnePageXAttributeName.opid)) as XBoundAttribute;
        var identity = attribute?.Tag as Enum;
        if (identity is null && @throw) node.ThrowPolicyException(OnePagePolicy.IdentityMustBeBound);
        return identity;
    }

    public static Enum? ToOPID(this XElement? node, bool @throw = false) => node.ToOPID(out _, @throw);

    /// <summary>
    /// Applies OnePage vocabulary to an existing XBoundObject enum graph without rebuilding it.
    /// </summary>
    public static XElement WithOPNames(this XElement model, Enum? stdName = null)
    {
        foreach (var node in model.Descendants())
        {
            if (node.Attributes().OfType<XBoundAttribute>()
                .SingleOrDefault(attribute => attribute.Tag is Enum && attribute.Name != "opid") is { } source)
            {
                if (node.Attribute("opid") is null)
                {
                    source.Remove();
                    node.Add(new XBoundAttribute("opid", source.Tag, source.Value));
                    if (stdName is not null) node.Name = stdName.ToString();
                }
                else
                {
                    node.ThrowPolicyException(OnePagePolicy.ModelBindingsMustBeAvailable);
                }
            }
        }
        return model;
    }

    /// <summary>
    /// Moves provisional content to the canonical node while preserving bound runtime objects.
    /// </summary>
    public static XElement MergeTo(this XElement? source, XElement destination)
    {
        if (source is not null && !ReferenceEquals(source, destination))
        {
            var sourceId = source.ToOPID();
            var destinationId = destination.ToOPID();
            var attributes = source.Attributes().ToArray();
            var conflicts = attributes.Where(attribute => attribute.Name != "opid")
                .Any(attribute => destination.Attribute(attribute.Name) is { } other
                    && !ReferenceEquals(attribute, other));
            var compatibleIdentity = sourceId is null || destinationId is null || Equals(sourceId, destinationId)
                || sourceId.IsAuto() || destinationId.IsAuto();
            if (compatibleIdentity && !conflicts && !destination.AncestorsAndSelf().Any(node => ReferenceEquals(node, source)))
            {
                if (destination.Name.LocalName == nameof(StdOnePageXElementName.tbd)) destination.Name = source.Name;
                foreach (var attribute in attributes)
                {
                    if (attribute.Name == "opid" && destination.Attribute("opid") is { } existing)
                    {
                        if (destinationId.IsAuto() && sourceId is not null && !sourceId.IsAuto())
                        {
                            existing.Remove();
                            attribute.Remove();
                            destination.Add(attribute);
                        }
                    }
                    else
                    {
                        attribute.Remove();
                        destination.Add(attribute);
                    }
                }
                // Reparent nodes. Materialize first!
                foreach (var node in source.Nodes().ToArray())
                {
                    node.Remove();
                    destination.Add(node);
                }
                // The source node is now defunct. Dispose if need be.
                if (source.Parent is not null) source.Remove();
            }
            else
            {
                source.ThrowPolicyException(OnePagePolicy.ModelBindingsMustBeAvailable);
            }
        }
        return destination;
    }

    /// <summary>
    /// Names a peer binding using the established HW uppercase-initial convention.
    /// </summary>
    public static string ToLowerCaseNameFromUpperCaseCharacters(this Type type, bool stripOnePage = false, bool stripImpl = true)
    {
        var name = type.Name;
        if (stripOnePage && name.StartsWith("OnePage", StringComparison.OrdinalIgnoreCase)) name = name.Substring(7);
        if (stripImpl && name.EndsWith("Impl", StringComparison.OrdinalIgnoreCase)) name = name.Substring(0, name.Length - 4);
        var initials = new string(name.Where(char.IsUpper).ToArray()).ToLowerInvariant();
        return initials.Length == 0 ? name.ToLowerInvariant() : initials;
    }

    public static T? GetOnePageAttribute<T>(this Type type) where T : Attribute => type.GetCustomAttribute<T>();

    public static T? GetOnePageAttribute<T>(this Enum identity) where T : Attribute =>
        identity.GetType().GetField(identity.ToString())?.GetCustomAttribute<T>();

    public static IOnePagePortableContext WithPropertyChangedInterop(this IOnePagePortableContext context,
        System.ComponentModel.PropertyChangedEventHandler handler)
    {
        context.PropertyChanged += handler;
        return context;
    }
}
