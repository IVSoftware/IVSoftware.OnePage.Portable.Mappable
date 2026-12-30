using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Deck;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.OnePage.Portable.Interface.Mappable.Policies;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using IVSoftware.OnePage.Portable.Mappable.Events;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using IVSoftware.Portable.Xml.Linq.XBoundObject.Placement;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using StdOnePageXAttributeName = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageXAttributeName;
using StdOnePageXElementName = IVSoftware.OnePage.Portable.Interface.Mappable.Enums.StdOnePageXElementName;

namespace IVSoftware.OnePage.Portable.Mappable;

/// <summary>
/// Supplies OnePage identity, canonical-node adoption and resolver helpers.
/// </summary>
public static partial class PortableFrameworkExtensions
{
    /// <summary>
    /// Finds the first direct XOP binding whose Tag references the supplied mappable or its current platform peer.
    /// </summary>
    public static XBoundAttribute? ReverseLookupXBA(this IOnePageMappable @this)
    {
        foreach (var xba in @this.XOP.Attributes().OfType<XBoundAttribute>())
        {
            if (ReferenceEquals(@this, xba.Tag))
            {
                return xba;
            }
            if (@this is IOnePagePlatformContext platformContext && ReferenceEquals(platformContext.PortableContext, xba.Tag))
            {
                return xba;
            }
            if (@this is IOnePagePortableContext portableContext && ReferenceEquals(portableContext.PlatformContext, xba.Tag))
            {
                return xba;
            }
        }
        return null;
    }

    public static XBoundAttribute WithPreferredContext(this XBoundAttribute @this, out UpgradeContextResult result)
    {
        if (@this.Tag is IOnePageMappable opm)
        {
            if(opm is IOnePagePlatformContext)
            {
                result = UpgradeContextResult.PlatformContextAlreadyFound;
            }
            else
            {
                if(opm.PlatformContext is IOnePagePlatformContext platform)
                {
                    @this.Tag = platform;
                    result = UpgradeContextResult.UpgradedToPlatformContext;
                }
                else
                {
                    result = UpgradeContextResult.PlatformContextNotFound;
                }
            }
        }
        else
        {
            result = UpgradeContextResult.MappableContextNotFound;
        }
        return @this;
    }

    /// <summary>
    /// Forms a compact lowercase XML label from the uppercase characters of a type's simple name.
    /// </summary>
    /// <remarks>
    /// The defaults retain OnePage and strip a terminal Impl, so ordinary counterpart
    /// names such as OnePageClickable and OPClickableImpl both produce "opc".
    /// Keeping stripImpl true avoids changing the binding label between portable
    /// and platform contexts. Prefix and suffix comparisons ignore case ordinally.
    ///
    /// Every uppercase character is retained, including consecutive acronym letters.
    /// Final lowercasing uses the current culture, preserving the OPHW behavior.
    /// Namespaces, declaring types, and generic arguments do not contribute to the
    /// label. A generic arity suffix prevents terminal Impl removal from Type.Name.
    /// Labels can collide or be empty; this helper performs no XML-name validation.
    /// </remarks>
    public static string ToLowerCaseNameFromUpperCaseCharacters(
        this Type @this, 
        bool stripOnePage = false, 
        bool stripImpl = true)
    {
        var name = @this.Name;
        if (stripOnePage && name.StartsWith("onepage", StringComparison.OrdinalIgnoreCase))
            name = name.Substring(7);
        if (stripImpl && name.EndsWith("impl", StringComparison.OrdinalIgnoreCase))
            name = name.Substring(0, name.Length - 4);

        var result = string.Join(
            string.Empty,
            name.Where(_ => char.IsUpper(_)))
            .ToLower();

        return string.IsNullOrEmpty(result) ? @this.Name.ToLower() : result;
    }

    /// <summary>
    /// Returns the bound OnePage identity and its attribute.
    /// </summary>
    public static Enum? ToOPID(this XElement xel, out XBoundAttribute? xba, bool @throw = false)
    {
        xba = null;
        switch (xel?.Attribute(nameof(StdOnePageXAttributeName.opid)))
        {
            case XBoundAttribute valid:
                xba = valid;
                if (xba.Tag is Enum opid)
                {
                    return opid;
                }
                break;
            case XAttribute attr:
                xel.ThrowHard<InvalidCastException>("The opid is expected to be an enum.");
                break;
            case null:
                {   /* G T K */
                    // Perfectly legal.
                }
                return null;
        }

        if (@throw)
        {
            xel.ThrowPolicyException(EUDContractPolicy.IdError);
        }
        return null;
    }

    /// <summary>
    /// Returns the bound OnePage identity without exposing its attribute.
    /// </summary>
    public static Enum? ToOPID(this XElement xel, bool @throw = false)
        => xel.ToOPID(out var _, @throw);

    /// <summary>
    /// Binds an OPID fluently while preserving existing identity and auto-alias rules.
    /// </summary>
    /// <remarks>
    /// A null receiver becomes a provisional tbd node. Equal identities are benign;
    /// an incoming auto ID leaves an existing bound identity authoritative. A declared
    /// ID can replace an existing auto ID by updating the original XBoundAttribute.
    /// Different declared identities are rejected through the EUD policy stream.
    /// A handled rejection returns the existing node without changing its binding.
    ///
    /// includeText applies only when creating the initial OPID binding. Identity is
    /// the bound Enum object, not parsed XML text. Binding uses the existing XML
    /// helpers and native change events; this method does not create components,
    /// perform type discovery, merge nodes, or populate a DualKeyLookup.
    /// </remarks>
    public static XElement WithBoundOPID(
        this XElement? @this,
        Enum opid,
        bool includeText = false)
    {
        @this ??= new XElement(nameof(StdOnePageXElementName.tbd));
        if (@this.ToOPID(out XBoundAttribute? xba) is { } exists)
        {
            if (Equals(opid, exists))
            {
                // This is reentry by design - a way to ensure that
                // evolving laterals are assigned the correct opid.
            }
            else
            {
                if (opid.IsAuto())
                {
                    // This is a common, supported scenario where a preset type is
                    // leveraged by using it elsewhere under a unique autogen alias.
                }
                else if (exists.IsAuto())
                {
                    // This is a common replace scenario e.g. when
                    // the OnePageId property changes a mutable id.
                    xba!.Tag = opid;
                    xba.Value = $"[{opid.ToFullKey()}]";
                }
                else
                {
                    @this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
                    return @this;
                }
            }
        }
        else
        {
            if (includeText)
            {
                @this.SetAttributeValue(nameof(StdAttributeNameXBoundViewObject.text), opid.ToString());
            }
            @this.SetBoundAttributeValue(
                opid,
                nameof(StdOnePageXAttributeName.opid),
                $"[{opid.ToFullKey()}]");
        }
        return @this;
    }

    /// <summary>
    /// Set OPID with nullable receiver and immutability 
    /// checks but without fluent semantics.
    /// </summary>
    public static void SetBoundOPID(
        this XElement? @this,
        Enum opid,
        bool includeText = false)
    {
        if (@this is null) throw new ArgumentException(nameof(@this));
        @this.WithBoundOPID(opid, includeText);
    }

    /// <summary>
    /// Fluently adds XOP to PXOP
    /// </summary>
    public static XElement WithAddLast(
        this XElement @this,
        XElement pxop)
    {
        pxop.Add(@this);
        return @this;
    }

    /// <summary>
    /// Gets [Description] or name of member
    /// </summary>
    public static string ToText(this Enum @this, bool toFullKey = false) =>
        @this.GetCustomAttribute<DescriptionAttribute>()?.Description
        ?? (toFullKey ? @this.ToFullKey() : @this.ToString());


    /// <summary>
    /// Returns the most-derived IOnePageMappable interface type for this instance.
    /// </summary>
    /// <param name="throw">If true, throws when no valid interface is found.</param>
    /// <returns>The derived interface type, or null.</returns>
    public static Type? GetDerivedIMappable(
        this IOnePageMappable @this,
        params Type[] subclassOf)
        => @this.GetDerivedIMappable(false, subclassOf);
    public static Type? GetDerivedIMappable(
        this IOnePageMappable @this,
        bool @throw,
        params Type[] subclassOf)
        => @this.GetType().GetDerivedIMappable(@throw, subclassOf);
    public static Type? GetDerivedIMappable(
        this Type? @this,
        params Type[] subclassOf)
        => @this.GetDerivedIMappable(false, subclassOf);
    public static Type? GetDerivedIMappable(
        this Type? @this,
        bool @throw,
        params Type[] subclassOf)
    {
        if (@this is null)
        {
            return null;
        }
        else
        {
            // A known class carries its own interfaces, independent of assembly-load timing.
            // Local introspection includes non-public contracts; global candidates still come from TypeCache.
            IEnumerable<Type> interfaces = @this.IsInterface
                ? global::IVSoftware.Portable.Common.Common.TypeCache.Values
                    .Where(type => type.IsInterface && @this.IsAssignableFrom(type))
                    .Concat(new[] { @this })
                    .Distinct()
                : @this.GetInterfaces();

            List<Type> aspirants = interfaces
                .Where(type =>
                    typeof(IOnePageMappable).IsAssignableFrom(type) &&
                    type != typeof(IOnePageMappable) &&
                    !type.IsGenericType)
                .ToList();

            aspirants.Sort((a, b) =>
                (Equals(a, b))
                ? 0
                : a.IsAssignableFrom(b)
                    ? 1 : -1);

            if (subclassOf.Length == 0)
            {
                subclassOf = [typeof(IOnePagePortableContext), typeof(IOnePagePlatformContext)];
            }

            aspirants = aspirants
            .Where(sub =>
                !subclassOf.Any(super =>
                    Equals(super, sub) || sub.IsAssignableFrom(super)))
            .ToList();

            var first = aspirants.FirstOrDefault();
            return
                first is not null
                ? first
                : @throw
                ? throw new InvalidOperationException()
                : null;
        }
    }

    /// <summary>
    /// Reads the type's OnePageType declaration, preserving the original generic OnePageAttribute form.
    /// </summary>
    public static Type? GetOnePageTypeFromAttribute(this Type type)
        => GetDeclaredOnePageType(type);

    /// <summary>
    /// Reads an enum member's OnePageType declaration before component construction.
    /// </summary>
    public static Type? GetOnePageTypeFromAttribute(this Enum opid)
        => GetDeclaredOnePageType(opid.GetType().GetField(opid.ToString()));

    private static Type? GetDeclaredOnePageType(MemberInfo? declaration)
    {
        if (declaration is null) return null;

        Type? result = null;
        foreach (var attribute in declaration.GetCustomAttributes<OnePageAttribute>(inherit: false))
        {
            var attributeType = attribute.GetType();
            var declaredType = attribute is OnePageTypeAttribute onePageType
                ? onePageType.Type
                : attributeType.IsGenericType && attributeType.GetGenericTypeDefinition() == typeof(OnePageAttribute<>)
                    ? attributeType.GetGenericArguments()[0]
                    : null;
            if (declaredType is null) continue;

            if (result is not null)
            {
                declaration.ThrowHard<InvalidOperationException>(
                    $"Multiple OnePage type declarations are applied to {declaration.DeclaringType?.FullName ?? declaration.Name}.{declaration.Name}.");
                return null;
            }

            result = declaredType;
        }
        return result;
    }

    public static Enum Auto<T>(this T @this, uint? testValue = null) where T : Enum
    {
        var autoId = testValue ?? Framework.GetAutoIncrementUINT();
        T auto = (T)Enum.ToObject(typeof(T), autoId);
#if DEBUG
        var cMe = auto.ToFullKey();
#endif
        return (T)auto;
    }

    /// <summary>
    /// Reports a conventional Create-zero ID when the enum has no explicit auto-ID policy.
    /// </summary>
    public static event EventHandler<AutoIdDetectionEventArgs>? AutoIdDetection;

    /// <summary>
    /// Honors the enum's explicit auto-ID policy before applying numeric and Create-zero conventions.
    /// </summary>
    public static bool IsAuto(this object value)
    {
        if (value is not Enum opid)
        {
            return false;
        }

        var enumType = opid.GetType();
#if (DEBUG && !DEBUGNUGET) || USE_STAGED
        // Remove this guard when the pinned Interface package includes AutoAttribute.
        if (enumType.GetCustomAttribute<AutoAttribute>(inherit: false) is { } policy)
        {
            return policy.IsAuto;
        }
#endif
        var memberName = opid.ToString();

        if (Equals(opid, Enum.ToObject(enumType, 0)) &&
            memberName == "Create" &&
            Enum.GetNames(enumType).Length == 1)
        {
            var typeName = enumType.Name;
            var e = new AutoIdDetectionEventArgs(
                opid,
                typeName.EndsWith("Id", StringComparison.Ordinal) ||
                typeName.EndsWith("ID", StringComparison.Ordinal));

            AutoIdDetection?.Invoke(opid, e);
            return e.IsAuto;
        }

        return uint.TryParse(memberName, out _);
    }


    /// <summary>
    /// Supplies the Type.IsAssignableTo operation for the .NET Standard 2.0 target.
    /// </summary>
    internal static bool IsAssignableTo(this Type type, Type? target)
        => target?.IsAssignableFrom(type) ?? false;


    /// <summary>
    /// FLUENT: Applies <c>RenameIdAttribute()</c> to all descendant elements in the tree.
    /// 
    /// Intended to be chained immediately after <c>BuildNestedEnum()</c>, this method enforces
    /// a strict identity normalization pass: nodes with a single XBound Enum attribute (and no existing [opid])
    /// are promoted to use [opid] consistently.
    /// 
    /// Use this to ensure uniform identity mapping across the generated XElement graph.
    /// </summary>

    public static XElement RenameIdAttributes(this XElement @this)
    {
        foreach (var desc in @this.Descendants())
        {
            desc.RenameIdAttribute();
        }
        return @this;
    }

    /// <summary>
    /// FLUENT: If a single XBound Enum attribute exists and no [opid] is already present,
    /// replaces it with a new [opid] XBoundAttribute carrying the same tag and value.
    /// </summary>
    public static XElement RenameIdAttribute(this XElement @this)
    {
        if (@this
            .Attributes()
            .OfType<XBoundAttribute>()
            .SingleOrDefault(_ =>
                _.Tag is Enum && _.Name != nameof(StdOnePageXAttributeName.opid)
            )
            is { } xbaSrce)
        {
            xbaSrce.Remove();
            var xbaDest = new XBoundAttribute(
                name: nameof(StdOnePageXAttributeName.opid),
                tag: xbaSrce.Tag,
                text: xbaSrce.Value);
            @this.Add(xbaDest);
        }
        return @this;
    }

    /// <summary>
    /// Returns the existing platform lateral when available, otherwise the supplied lateral.
    /// </summary>
    /// <remarks>
    /// Preserves existing peer identities and bilateral attachment.
    /// </remarks>
    public static T AsTolerantPlatformContext<T>(this T opm)
        where T : IOnePageMappable
    {
        if (opm.GetDerivedIMappable() is { } iopm)
        {
            // A platform lateral already represents the preferred endpoint.
            if (opm is IOnePagePlatformContext)
            {
                return opm;
            }

            // Follow the portable peer's existing bilateral connection.
            if (opm is IOnePagePortableContext portableContext &&
                portableContext.PlatformContext is IOnePageMappable validRedirect)
            {
                return (T)validRedirect;
            }
        }

        // Preserve the original endpoint when no platform lateral is attached.
        return opm;
    }

    /// <summary>
    /// Returns the existing platform lateral when available, otherwise the supplied lateral.
    /// </summary>
    /// <remarks>
    /// Preserves existing peer identities and bilateral attachment.
    /// </remarks>
    public static T AsInsistentPlatformContext<T>(this T opm)
        where T : IOnePageMappable
    {
        if (opm.GetDerivedIMappable() is { } iopm)
        {
            // A platform lateral already represents the preferred endpoint.
            if (opm is IOnePagePlatformContext)
            {
                return opm;
            }

            // Follow the portable peer's existing bilateral connection.
            if (opm is IOnePagePortableContext portableContext &&
                portableContext.PlatformContext is IOnePageMappable validRedirect)
            {
                return (T)validRedirect;
            }
        }
        // Preserve the original endpoint when no platform lateral is attached.
        opm.ThrowHard<InvalidCastException>($"Expecting {opm.GetType()} resolves to PlatformContext.");
        return opm;
    }

    public static FrameworkEventSender AsFrameworkEventSender(this object? sender, Enum eventId)
        => new(sender, eventId);

    public static FrameworkEventSender AsFrameworkEventSender(this object? sender, StdFrameworkEventId eventId)
        => sender.AsFrameworkEventSender((Enum)eventId);

    public static void RenameAttribute(
    this XElement @this,
    string nameBefore,
    string nameAfter) => @this.WithRenameAttribute(nameBefore, nameAfter);

    public static XElement WithRenameAttribute(
    this XElement @this,
    string nameBefore,
    string nameAfter)
    {
        if (@this.Attribute(nameBefore) is not { } attribute)
        {
            return @this;
        }

        XName newName = nameAfter;
        if (attribute.Name == newName)
        {
            return @this;
        }

        // The current XBoundAttribute constructor discards namespaces.
        if (attribute is XBoundAttribute && newName.Namespace != XNamespace.None)
        {
            throw new NotSupportedException("Namespaced XBoundAttribute names are not supported.");
        }

        using (Framework.ModelChangeAuthorityHost.RequestAuthority(ModelChangeAuthority.RenameAttribute))
        {
            if (Framework.ModelChangeAuthorityHost.Authority == ModelChangeAuthority.RenameAttribute)
            {
                XAttribute renamed = attribute is XBoundAttribute bound
                    ? new XBoundAttribute(
                        name: newName,
                        tag: bound.Tag,
                        text: attribute.Value,
                        options: SetOption.None)
                    {
                        // Preserve empty or whitespace values despite constructor fallback.
                        Value = attribute.Value,
                    }
                    : new XAttribute(newName, attribute.Value);

                // A duplicate-name failure leaves the original attribute attached.
                @this.Add(renamed);
                attribute.Remove();
            }

            return @this;
        }
    }
    public static TCustomId WithRenameAttribute<TCustomId>(
        this TCustomId @this,
        string nameBefore,
        string nameAfter)
        where TCustomId: IOnePageMappable
    {
        @this.XOP.RenameAttribute(nameBefore, nameAfter);
        return @this;
    }

    /// <summary>
    /// Assigns an explicit temporary key to a node and its bound owners before admission.
    /// </summary>
    /// <remarks>
    /// An OPID is a key, never an index. Keep the numeric spelling even for Create at zero.
    /// </remarks>
    public static XElement WithCustomAutoId<T>(
        this XElement @this,
        uint id)
        where T : Enum
    {
        if (@this.Attribute(StdOnePageXAttributeName.opid) is not XBoundAttribute xba)
        {
            @this.ThrowSoft<NotSupportedException>("Expecting an 'opid' attribute.");
            return @this;
        }

        var custom = (T)Enum.ToObject(typeof(T), id);
        var owners = @this.Attributes().OfType<XBoundAttribute>()
            .Select(attribute => attribute.Tag)
            .OfType<IOnePageMappable>()
            .Where(owner => ReferenceEquals(owner.XOP, @this))
            .ToArray();

        if ((xba.Tag is Enum current && !Equals(current, custom) && !current.IsAuto()) ||
            owners.Any(owner => !Equals(owner.OnePageId, custom) && !owner.OnePageId.IsAuto()))
        {
            @this.ThrowPolicyException(EUDContractPolicy.ImmutableViolation);
            return @this;
        }

        // Bind first so the public setter sees the chosen key instead of a competing auto alias.
        if (!Equals(xba.Tag, custom)) xba.Tag = custom;
        var text = $"[{typeof(T).Name}.{id}]";
        if (xba.Value != text) xba.Value = text;
        foreach (var owner in owners)
        {
            if (!Equals(owner.OnePageId, custom)) owner.OnePageId = custom;
        }
        return @this;
    }

    public static TSelf WithSelfBind<TSelf>(
        this TSelf @this,
        string? name = null,
        string? text = null)
        where TSelf : IOnePageMappable
    { 
        if(@this.ReverseLookupXBA() is { } xbaExists)
        {
#if DEBUG
            @this.ThrowHard<NotImplementedException>("Arbitration with existing XBA has not been implemented.");
#endif
        }
        else
        {
            name ??= @this.GetType().ToLowerCaseNameFromUpperCaseCharacters();
            @this.XOP.SetBoundAttributeValue(@this, name: name, text: text);
        }
        return @this;
    }

    public static TSelf WithSelfBind<TSelf>(
        this TSelf @this,
        Enum stdName,
        string? text = null)
        where TSelf : IOnePageMappable
    {
        if (@this.ReverseLookupXBA() is { } xbaExists)
        {
#if DEBUG
            @this.ThrowHard<NotImplementedException>("Arbitration with existing XBA has not been implemented.");
#endif
        }
        else
        {
            @this.XOP.SetBoundAttributeValue(@this, name: stdName.ToString(), text: text);
        }
        return @this;
    }
}
