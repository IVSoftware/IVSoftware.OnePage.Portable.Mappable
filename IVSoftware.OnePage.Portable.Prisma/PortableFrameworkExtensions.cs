using System.Reflection;
using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.Policies;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using IVSoftware.Portable.Xml.Linq.XBoundObject.Placement;
using System.Xml.Linq;
using IOnePageImpl = IVSoftware.OnePage.Portable.IOnePagePortableContext;
using IOnePageUIOR = IVSoftware.OnePage.Portable.IOnePagePlatformContext;
using IOnePageMappableOR = IVSoftware.OnePage.Portable.IOnePageMappable;

namespace IVSoftware.OnePage.Portable;

/// <summary>
/// Supplies OnePage identity, canonical-node adoption and resolver helpers.
/// </summary>
public static partial class PortableFrameworkExtensions
{
        /// <summary>
        /// Bilateral-construction linchpin: finds the existing XBA for the mappable or its platform peer.
        /// </summary>
        /// <remarks>
        /// BILATERAL CONSTRUCTION: the portable side can construct the platform side, or
        /// the platform side can construct its portable counterpart. When either path
        /// encounters an existing peer binding, it must reuse that original XBoundAttribute.
        /// Its Tag can change from the portable object to the platform object while the
        /// attribute itself and the retained portable counterpart keep their identities.
        /// Creating a second binding would split the component's representation in XOP.
        ///
        /// This canonical peer lookup recognizes the actual mappable reference and its
        /// current PlatformContext reference, regardless of which is currently in Tag.
        /// The shared mappable contract supplies the peer relationship; the role interfaces
        /// distinguish portable and platform participation. Matching names or assignable
        /// types alone cannot establish which particular component owns the binding.
        ///
        /// Preserve OPHW's first-match rule and attribute order. This method does not
        /// allocate, cache, retag, traverse other nodes, or enforce a single-match rule.
        /// Call it before replacing PlatformContext when locating the previous peer's
        /// binding; afterward that previous reference is no longer part of the search.
        ///
        /// The caller owns peer construction, reciprocal references, and retagging. This
        /// method supplies the existing binding; it does not itself prevent a caller from
        /// constructing another portable instance or establish full peer readiness.
        ///
        /// The legacy object overload's cached-lateral shortcut and the strict type and
        /// predicate overloads serve different contracts and are not part of this lookup.
        /// </remarks>
        public static XBoundAttribute? ReverseLookupXBA(this XElement @this, IOnePageMappable opm)
        => @this.Attributes().OfType<XBoundAttribute>().FirstOrDefault(_ =>
                ReferenceEquals(_.Tag, opm) ||
                (opm.PlatformContext is not null && ReferenceEquals(_.Tag, opm.PlatformContext)));

        /// <summary>
        /// Forms a compact lowercase XML label from the uppercase characters of a type's simple name.
        /// </summary>
        /// <remarks>
        /// The defaults retain OnePage and strip a terminal Impl, so ordinary counterpart
        /// names such as OnePageClickable and OnePageClickableImpl both produce "opc".
        /// Keeping stripImpl true avoids changing the binding label between portable
        /// and platform contexts. Prefix and suffix comparisons ignore case ordinally.
        ///
        /// Every uppercase character is retained, including consecutive acronym letters.
        /// Final lowercasing uses the current culture, preserving the OPHW behavior.
        /// Namespaces, declaring types, and generic arguments do not contribute to the
        /// label. A generic arity suffix prevents terminal Impl removal from Type.Name.
        /// Labels can collide or be empty; this helper performs no XML-name validation.
        /// </remarks>
        public static string ToLowerCaseNameFromUpperCaseCharacters(this Type @this, bool stripOnePage = false, bool stripImpl = true)
        {
            var name = @this.Name;
            if (stripOnePage && name.StartsWith("onepage", StringComparison.OrdinalIgnoreCase)) name = name.Substring(7);
            if (stripImpl && name.EndsWith("impl", StringComparison.OrdinalIgnoreCase)) name = name.Substring(0, name.Length - 4);
            return string.Join(
                string.Empty,
                name.Where(_ => char.IsUpper(_)))
            .ToLower();
        }

        /// <summary>
        /// Returns the bound OnePage identity and its attribute.
        /// </summary>
        public static Enum? ToOPID(this XElement xel, out XBoundAttribute? xba, bool @throw = false)
        {
            xba = xel?.Attribute(nameof(StdOnePageXAttributeName.opid)) as XBoundAttribute;
            if (xba?.Tag is Enum opid)
            {
                return opid;
            }
            else
            {
                if (@throw)
                {
                    xel.ThrowPolicyException(EUDContractPolicy.IdError);
                }
                return null;
            }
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
        /// Returns the most-derived IOnePageMappable interface type for this instance.
        /// </summary>
        /// <param name="throw">If true, throws when no valid interface is found.</param>
        /// <returns>The derived interface type, or null.</returns>
        public static Type? GetDerivedIMappable(
            this IOnePageMappableOR @this,
            params Type[] subclassOf)
            => @this.GetDerivedIMappable(false, subclassOf);
        public static Type? GetDerivedIMappable(
            this IOnePageMappableOR @this,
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
                // Cache all the derived-only IOnePageMappable interfaces in the domain
                if (!_visited.Any())
                {
                    foreach (var dtype in global::IVSoftware.Portable.Common.Common.TypeCache.Values
                        .Where(_ =>
                            _.IsInterface &&
                            _.IsAssignableTo(typeof(IOnePageMappableOR)) &&
                            _.GetCustomAttribute<OnePageDerivedTypeAttribute>()?.Value != false &&
                            !_.IsGenericType))
                    {
                        _visited.Add(dtype);
                    }
                }

                List<Type> aspirants =
                    _visited
                    .Where(_ =>
                        @this.IsInterface
                        ? _.IsAssignableTo(@this)
                        : _.IsAssignableFrom(@this))
                    .ToList();

                aspirants.Sort((a, b) =>
                    (Equals(a, b))
                    ? 0
                    : a.IsAssignableFrom(b)
                        ? 1 : -1);

                var actual = string.Join(Environment.NewLine, aspirants.Select(_ => _.FullName));

                if (subclassOf.Length == 0)
                {
                    subclassOf = [typeof(IOnePageImpl), typeof(IOnePageUIOR)];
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
        private static HashSet<Type> _visited = new();

        /// <summary>
        /// - Retrieves a OnePage attribute applied to an Enum member, or null if not found.
        /// - Throws if multiple attributes of type TAttr are applied to the same Enum member.
        /// - To retrieve intentional multiple attributes, call GetOnePageAttributes() instead.
        /// </summary>
        public static TAttr? GetOnePageAttribute<TAttr>(this Enum opid)
            where TAttr : OnePageAttribute
            => opid
                .GetType()
                .GetField(opid.ToString())
                ?.GetCustomAttributes<TAttr>()
                .SingleOrDefault();

        /// <summary>
        /// Retrieves a OnePage attribute applied to a type, typically an Enum type used in OnePage configuration.
        /// Returns null if the attribute is not found.
        /// </summary>
        public static TAttr? GetOnePageAttribute<TAttr>(this Type enumType)
            where TAttr : OnePageAttribute
            => enumType.GetCustomAttribute<TAttr>(inherit: false);

        public static Enum Auto<T>(this T @this, uint? testValue = null) where T : Enum
        {
            var autoId = testValue ?? Framework.GetAutoIncrementUINT();
            T auto = (T)Enum.ToObject(typeof(T), autoId);
#if DEBUG
            var cMe = auto.ToFullKey();
#endif
            return (T)auto;
        }

        public static bool IsAuto(this object @this)
        {
            if (@this is Enum value)
            {
                // True if we CAN'T parse it.
                return uint.TryParse(value.ToString(), out var _);
            }
            return false;
        }


    /// <summary>
    /// Supplies the Type.IsAssignableTo operation for the .NET Standard 2.0 target.
    /// </summary>
    internal static bool IsAssignableTo(this Type type, Type? target)
        => target?.IsAssignableFrom(type) ?? false;
}
