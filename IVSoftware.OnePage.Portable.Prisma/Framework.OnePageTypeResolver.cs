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
    /// Other branches remain unresolved for the application's static Framework.PreviewType event.
    /// Resolution neither constructs objects nor caches a winning type on a model node.
    /// </remarks>
    public static class OnePageTypeResolver
    {
        /// <summary>
        /// Resolves a representation, preferring UI when one portable/platform lateral pair remains.
        /// </summary>
        public static Type? Resolve(Enum onePageId, Type contractType) =>
            Resolve(onePageId, contractType, OnePageLateralPreference.PreferUI);

        /// <summary>
        /// Applies ordered hints, derivation and lateral preference, then always raises Framework.PreviewType.
        /// </summary>
        public static Type? Resolve(Enum onePageId, Type contractType, OnePageLateralPreference preference) =>
            ResolveCore(onePageId, contractType, preference, typeof(OnePageTypeResolver));

        internal static Type? ResolveCore(Enum onePageId, Type contractType, OnePageLateralPreference preference,
            object sender, Func<IEnumerable<Type>>? discoverTypes = null, EventHandler<PreviewTypeEventArgs>? localPreview = null)
        {
            if (onePageId is null) throw new ArgumentNullException(nameof(onePageId));
            if (contractType is null) throw new ArgumentNullException(nameof(contractType));
            if (preference != OnePageLateralPreference.PreferUI && preference != OnePageLateralPreference.PreferImpl)
                throw new ArgumentOutOfRangeException(nameof(preference));

            // OPHW's declaration-enum hints take priority over the supplied concrete anchor's hints.
            var hints = ReadHints(onePageId.GetType()).Concat(ReadHints(contractType)).ToArray();
            var candidates = IsConcrete(contractType) && hints.Length == 0
                ? new[] { contractType }
                : (discoverTypes?.Invoke() ?? "*".GetAppDomainTypes())
                    .Concat(IsConcrete(contractType) ? new[] { contractType } : Array.Empty<Type>())
                    .Where(type => IsConcrete(type) && contractType.IsAssignableFrom(type)).Distinct().ToArray();
            var eligible = candidates.Where(type => type.GetCustomAttribute<OnePageDerivedTypeAttribute>(inherit: false)?.Value != false)
                .ToArray();

            Type? best = null;
            foreach (var name in hints)
            {
                var matches = eligible.Where(type => MatchesHint(type, name)).ToArray();
                if (matches.Length == 1)
                {
                    best = matches[0];
                    break;
                }
            }
            best ??= SelectMostDerived(eligible, preference);

            var preview = new PreviewTypeEventArgs(onePageId, contractType, candidates, best);
            localPreview?.Invoke(sender, preview);
            RaiseEvent(sender, preview);
            if (preview.BestUI is { } selected && (!IsConcrete(selected) || !contractType.IsAssignableFrom(selected)))
                throw new InvalidOperationException("The resolved representation must be concrete and implement its declared contract.");
            return preview.BestUI;
        }

        private static Type? SelectMostDerived(Type[] candidates, OnePageLateralPreference preference)
        {
            var leaves = candidates.Where(type => !candidates.Any(other => other != type && type.IsAssignableFrom(other)))
                .ToArray();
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
