using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Common;
using IVSoftware.OnePage.Portable.Interface.Mappable.Enums;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using static IVSoftware.Portable.Common.Common;

namespace IVSoftware.OnePage.Portable.Mappable.Events
{
    /// <summary>
    /// Discovers portable and platform candidates for PreviewType arbitration.
    /// </summary>
    [OnePageSkill("Disambiguating OnePage discovery",
        "Declarative discovery proposes. PreviewType arbitrates.",
        "A usable OnePageType declaration on the OPID preloads PreviewTypeEventArgs and ends inference. For instance discovery without one, start from the most-derived IOnePageMappable interfaces.",
        "Disambiguate at design time by declaring the specialized interface that identifies the intended component. A base contract also admits implementations of its derived contracts.",
        "Inspect PortableContexts and PlatformContexts independently. A unique candidate preloads the corresponding BestPortableContext or BestPlatformContext.",
        "On first realization of a declared destination, the deck raises PreviewType even when discovery found a unique match. Subscribe to Framework.PreviewType before realization to override a proposal or supply a missing choice. The deck checks the result against the declared contract.")]
    public class PreviewTypeEventArgs : HandledEventArgs
    {
        /// <summary>
        /// Discovers candidates from an existing component and its declared identity.
        /// </summary>
        public PreviewTypeEventArgs(IOnePageMappable opm) : this(opm, null) { }

        /// <summary>
        /// Discovers candidates from an enum declaration before any component is constructed.
        /// </summary>
        public PreviewTypeEventArgs(Enum opid) : this(null, opid) { }

        /// <summary>Use a contract supplied by record metadata with the same discovery and arbitration path.</summary>
        public PreviewTypeEventArgs(Enum opid, Type declaration) : this(null, opid, declaration) { }

        private PreviewTypeEventArgs(IOnePageMappable? opm, Enum? opid, Type? declaration = null)
        {
            _opm = opm;
            _opid = opid;
            if (opm is null && opid is null)
            {
                this.ThrowHard<ArgumentException>(
                    $"{nameof(PreviewTypeEventArgs)} requires a non-null mappable instance or enum identity.");
            }
            else
            {
                Type[] concreteCandidates;

                // Short-circuit on an authoritative member declaration.
                if ((declaration ?? (opid ?? opm!.OnePageId).GetOnePageTypeFromAttribute()) is { } typeFromMember &&
                    !typeFromMember.ContainsGenericParameters &&
                    (typeFromMember.IsInterface ||
                        (typeFromMember.IsClass && !typeFromMember.IsAbstract)))
                {

                    if (typeFromMember.IsClass)
                    {
                        // The declared concrete class is authoritative.
                        concreteCandidates = [typeFromMember];

                        // Resolve its OnePage interface using the existing helper.
                        if (typeFromMember.GetDerivedIMappable() is { } derivedInterface)
                        {
                            BestDerivedOnePageInterface = derivedInterface;
                            DerivedOnePageInterfaces = [derivedInterface];
                        }
                    }
                    else
                    {
                        // The declared interface is authoritative.
                        BestDerivedOnePageInterface = typeFromMember;
                        DerivedOnePageInterfaces = [typeFromMember];

                        // A specialized implementation also satisfies its base contract.
                        concreteCandidates =
                            TypeCache.Values
                            .Where(candidate =>
                                candidate.IsClass &&
                                !candidate.IsAbstract &&
                                !candidate.ContainsGenericParameters &&
                                typeFromMember.IsAssignableFrom(candidate))
                            .Distinct()
                            .ToArray();
                    }

                    // Classify the candidates by their implemented context roles.
                    PortableContexts = concreteCandidates
                        .Where(candidate =>
                            typeof(IOnePagePortableContext).IsAssignableFrom(candidate))
                        .ToArray();

                    PlatformContexts = concreteCandidates
                        .Where(candidate =>
                            typeof(IOnePagePlatformContext).IsAssignableFrom(candidate))
                        .ToArray();

                    // Select only definitive results.
                    BestPortableContext = PortableContexts.Length == 1
                        ? PortableContexts[0]
                        : null;

                    BestPlatformContext = PlatformContexts.Length == 1
                        ? PlatformContexts[0]
                        : null;

                    // Authority ends this discovery path.
                    // Any unresolved context role remains null.
                    return;
                }
                // An enum-only request remains unresolved for application PreviewType arbitration.
                if (opm is null) return;

                // Collect the instance's interfaces derived from IOnePageMappable.
                var onePageInterfaces = opm
                    .GetType()
                    .GetInterfaces()
                    .Where(interfaceType =>
                        interfaceType != typeof(IOnePageMappable) &&
                        typeof(IOnePageMappable).IsAssignableFrom(interfaceType))
                    .ToArray();

                // Depth zero identifies interfaces with no more-derived interface
                // in this instance's set. Unrelated branches can each have depth zero.
                var interfacesWithDepth = onePageInterfaces
                    .Select(interfaceType => new
                    {
                        Type = interfaceType,
                        Depth = localGetDepth(interfaceType),
                    })
                    .OrderBy(entry => entry.Depth)
                    .ToArray();

                DerivedOnePageInterfaces = interfacesWithDepth
                    .Select(entry => entry.Type)
                    .ToArray();

                var depthZeroInterfaces = interfacesWithDepth
                    .Where(entry => entry.Depth == 0)
                    .Select(entry => entry.Type)
                    .ToArray();

                // A single most-derived interface is definitive.
                if (depthZeroInterfaces.Length == 1)
                {
                    BestDerivedOnePageInterface = depthZeroInterfaces[0];
                }

                // Discover concrete implementations through the existing type cache.
                // A candidate must implement at least one depth-zero interface.
                concreteCandidates =
                    TypeCache
                    .Values
                    .Where(candidate =>
                        candidate.IsClass &&
                        !candidate.IsAbstract &&
                        !candidate.ContainsGenericParameters &&
                        depthZeroInterfaces.Any(anchor =>
                            anchor.IsAssignableFrom(candidate)))
                    .Distinct()
                    .ToArray();

                // Retain all matches; Best selection belongs to the next ticket.
                PortableContexts = concreteCandidates
                    .Where(candidate =>
                        typeof(IOnePagePortableContext).IsAssignableFrom(candidate))
                    .ToArray();

                PlatformContexts = concreteCandidates
                    .Where(candidate =>
                        typeof(IOnePagePlatformContext).IsAssignableFrom(candidate))
                    .ToArray();

                BestPortableContext = PortableContexts.Length == 1
                    ? PortableContexts[0]
                    : null;

                BestPlatformContext = PlatformContexts.Length == 1
                    ? PlatformContexts[0]
                    : null;

                #region L o c a l F x

                // Measure down from the most-derived interfaces, which have depth zero.
                int localGetDepth(Type interfaceType)
                    => onePageInterfaces
                        .Where(other =>
                            other != interfaceType &&
                            interfaceType.IsAssignableFrom(other))
                        .Select(other => localGetDepth(other) + 1)
                        .DefaultIfEmpty(0)
                        .Max();

                #endregion L o c a l F x
            }
        }

        private readonly IOnePageMappable? _opm;
        private readonly Enum? _opid;

        [Flags]
        enum Weight
        {
            NotNull = 0x1,
            IsLessDerived = 0x2,
            Concrete = 0x4,
        }
        /// <summary>
        /// Retains the enum-only request identity or observes the existing component's identity.
        /// </summary>
        public Enum OnePageId => _opm?.OnePageId ?? _opid!;

        /// <summary>
        ///  Fluent self-raise.
        /// </summary>
        public static PreviewTypeEventArgs Raise(FrameworkEventSender? sender, PreviewTypeEventArgs e, bool @throw = false)
        {
            return Framework.RaiseEvent(sender, e);
        }

        /// <summary>
        /// Gets the component interface derived from the request's discovery anchor.
        /// </summary>
        public Type BestDerivedOnePageInterface { get; } = typeof(IOnePageMappable);
        public Type[] DerivedOnePageInterfaces { get; } = [];


#if false // Deferred: required XOP types do not define ordered candidate selection.
        /// <summary>
        /// Gets whether the enum member declares ordered alternatives for the requested roles.
        /// </summary>
        public bool HasOrderedCandidates { get; }
#endif

        // End User Dev may choose to override these.
        public Type? BestPortableContext { get; set; }
        public Type? BestPlatformContext { get; set; }

        public Type[] PlatformContexts { get; } = [];
        public Type[] PortableContexts { get; } = [];
    }
}
