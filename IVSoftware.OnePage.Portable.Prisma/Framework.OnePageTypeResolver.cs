using System.Reflection;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.Events;
using IVSoftware.Portable.Common;

namespace IVSoftware.OnePage.Portable;

public static partial class Framework
{
    /// <summary>
    /// Resolves a concrete representation from its portable contract before platform construction.
    /// </summary>
    /// <remarks>
    /// Common owns the loaded-type inventory; OnePage owns hints, derivation, lateral arbitration and preview.
    /// Interface discovery has no naming restriction. Ordered declaration hints can select a type explicitly.
    /// A unique most-derived candidate wins; one platform/portable pair follows the requested preference.
    /// Pending resources restrict the primary selection to portable implementations; both role proposals remain visible.
    /// Other branches remain unresolved for the application's static Framework.PreviewType event.
    /// Resolution neither constructs objects nor caches a winning type on a model node.
    /// </remarks>
    public static class OnePageTypeResolver
    {
        /// <summary>
        /// Resolves a portable representation until resources load, then prefers its platform lateral.
        /// </summary>
        public static Type? Resolve(Enum onePageId, Type contractType) =>
            Resolve(onePageId, contractType, OnePageLateralPreference.PreferUI);

        /// <summary>
        /// Applies phase eligibility, ordered hints and lateral preference, then always raises Framework.PreviewType.
        /// </summary>
        public static Type? Resolve(Enum onePageId, Type contractType, OnePageLateralPreference preference) =>
            ResolveCore(onePageId, contractType, preference, typeof(OnePageTypeResolver));

        internal static Type? ResolveCore(Enum onePageId, Type contractType, OnePageLateralPreference preference,
            object sender, Func<IEnumerable<Type>>? discoverTypes = null, EventHandler<PreviewTypeEventArgs>? localPreview = null,
            Type? discoveryAnchor = null)
        {
            if (onePageId is null) throw new ArgumentNullException(nameof(onePageId));
            if (contractType is null) throw new ArgumentNullException(nameof(contractType));
            if (preference != OnePageLateralPreference.PreferUI && preference != OnePageLateralPreference.PreferImpl)
                throw new ArgumentOutOfRangeException(nameof(preference));

            // OPHW's declaration-enum hints take priority over the supplied concrete anchor's hints.
            var hints = ReadHints(onePageId.GetType())
                .Concat(discoveryAnchor is not null && discoveryAnchor != contractType
                    ? ReadHints(discoveryAnchor) : Array.Empty<string>())
                .Concat(ReadHints(contractType)).ToArray();
            var candidates = IsConcrete(contractType) && hints.Length == 0
                ? new[] { contractType }
                : (discoverTypes?.Invoke() ?? "*".GetAppDomainTypes())
                    .Concat(IsConcrete(contractType) ? new[] { contractType } : Array.Empty<Type>())
                    .Where(type => IsConcrete(type) && contractType.IsAssignableFrom(type)).Distinct().ToArray();
            var eligible = candidates.Where(type => type.GetCustomAttribute<OnePageDerivedTypeAttribute>(inherit: false)?.Value != false)
                .ToArray();
            var mostDerivedPlatformType = SelectUniqueMostDerived(eligible
                .Where(type => typeof(IOnePagePlatformContext).IsAssignableFrom(type)).ToArray());
            var mostDerivedPortableType = SelectUniqueMostDerived(eligible
                .Where(type => typeof(IOnePagePortableContext).IsAssignableFrom(type)).ToArray());
            var resourcesLoaded = FrameworkState == OnePageFrameworkState.ResourcesLoaded;
            var primaryCandidates = resourcesLoaded ? eligible : eligible.Where(IsPortableOnly).ToArray();
            var phasePreference = resourcesLoaded ? preference : OnePageLateralPreference.PreferImpl;

            Type? best = null;
            foreach (var name in hints)
            {
                var matches = primaryCandidates.Where(type => MatchesHint(type, name)).ToArray();
                if (matches.Length == 1)
                {
                    best = matches[0];
                    break;
                }
            }
            best ??= SelectMostDerived(primaryCandidates, phasePreference);

            var preview = new PreviewTypeEventArgs(onePageId, contractType, candidates, best,
                mostDerivedPlatformType, mostDerivedPortableType);
            localPreview?.Invoke(sender, preview);
            ApplyPhaseGuard(preview);
            RaiseEvent(sender, preview);
            if (preview.BestUI is { } selected && (!IsConcrete(selected) || !contractType.IsAssignableFrom(selected)))
                throw new InvalidOperationException("The resolved representation must be concrete and implement its declared contract.");
            ApplyPhaseGuard(preview);
            return preview.BestUI;
        }

        /// <summary>
        /// Defers phase-ineligible primary overrides without removing either role's discovery proposal.
        /// </summary>
        private static void ApplyPhaseGuard(PreviewTypeEventArgs preview)
        {
            if (FrameworkState != OnePageFrameworkState.ResourcesLoaded
                && preview.BestUI is { } selected && IsConcrete(selected)
                && preview.ContractType.IsAssignableFrom(selected) && !IsPortableOnly(selected))
            {
                preview.BestUI = null;
            }
        }

        private static bool IsPortableOnly(Type type) =>
            typeof(IOnePagePortableContext).IsAssignableFrom(type)
            && !typeof(IOnePagePlatformContext).IsAssignableFrom(type);

        private static Type[] GetMostDerived(Type[] candidates) =>
            candidates.Where(type => !candidates.Any(other => other != type && type.IsAssignableFrom(other))).ToArray();

        private static Type? SelectUniqueMostDerived(Type[] candidates)
        {
            var leaves = GetMostDerived(candidates);
            return leaves.Length == 1 ? leaves[0] : null;
        }

        private static Type? SelectMostDerived(Type[] candidates, OnePageLateralPreference preference)
        {
            // Narrow inheritance within each discovered branch before considering lateral roles.
            var leaves = GetMostDerived(candidates);
            if (leaves.Length == 1) return leaves[0];
            if (leaves.Length != 2) return null;

            Type? platform = null;
            Type? portable = null;
            foreach (var type in leaves)
            {
                var isPlatform = typeof(IOnePagePlatformContext).IsAssignableFrom(type);
                var isPortable = typeof(IOnePagePortableContext).IsAssignableFrom(type);
                // Sharing a component interface alone does not establish a platform/portable pair.
                if (isPlatform == isPortable) return null;
                if (isPlatform) platform = type;
                else portable = type;
            }
            // Preference chooses a peer's role; the platform class does not derive from the portable class.
            return platform is not null && portable is not null
                ? preference == OnePageLateralPreference.PreferUI ? platform : portable
                : null;
        }

        private static IEnumerable<string> ReadHints(Type type) =>
            type.GetCustomAttribute<OnePageDiscoveryHintAttribute>(inherit: false)?.Names ?? Array.Empty<string>();

        private static bool IsConcrete(Type type) => type.IsClass && !type.IsAbstract && !type.ContainsGenericParameters;

        private static bool MatchesHint(Type type, string name) =>
            type.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
            || type.FullName?.Equals(name, StringComparison.OrdinalIgnoreCase) == true;
    }
}
