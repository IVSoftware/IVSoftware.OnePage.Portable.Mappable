using IVSoftware.OnePage.Portable.Mappable;
using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable.Common;
using IVSoftware.OnePage.Portable.Mappable.Enums;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Diagnostics;

// OPHW source: 1eeb18288abd7620f2c878ed5694ec728fe10491, Events/PreviewTypeEventArgs.cs.
// Preserve the resolver's arbitration, comments and resolved-result cache.
namespace IVSoftware.OnePage.Portable.Mappable.Events
{
    /// <summary>
    /// Self-raising event that initiates discovery of minimally-derived concrete types.
    /// </summary>
    [Obsolete("NSAF")]
    public class PreviewTypeEventArgs<T>
        : PreviewTypeEventArgs
        where T : IOnePageMappable
    {
        static PreviewTypeEventArgs()
        {
            Framework.RegisterEventHandler(
                (typeof(PreviewTypeEventArgs<T>), Framework.OnPreviewType));
        }

        public PreviewTypeEventArgs(Enum opid) 
            : base(opid: opid, basedOn: typeof(T))
        { }
    }

    /// <summary>
    /// Self-raising event that initiates discovery of minimally-derived concrete types.
    /// </summary>
    public class PreviewTypeEventArgs : HandledEventArgs
    {
        public PreviewTypeEventArgs(Enum opid, Type? basedOn)
            : this(opid, basedOn, PreviewTypeRoles.Canonical) { }

        // For now 261207, internal because Framework can raise.
        internal PreviewTypeEventArgs(Enum opid, Type? basedOn, PreviewTypeRoles roles)
        {
            if (opid is null) throw new ArgumentNullException(nameof(opid));
            if (opid is OnePageReserved) throw new InvalidOperationException(opid.ToFullKey());

            OnePageId = opid;
            _roles = roles;
            var declaration = opid.GetOnePageAttribute<OnePageTypesAttribute>();
            IReadOnlyList<Type> knownTypes = declaration?.Types ?? [];
            IReadOnlyList<string> knownNames = declaration?.Names ?? [];

            // Multiple Types or explicit names are ordered alternatives for each role. Resolve them
            // per request so an EUD decision cannot stand in for a later declaration scan.
            // An exhausted role remains open for PreviewType, even without a caller anchor.
            HasOrderedCandidates = knownTypes.Count > 1 || knownNames.Count > 0;
            if (HasOrderedCandidates)
            {
                var contract = basedOn is { IsInterface: true }
                    ? basedOn != roles.Portable && basedOn != roles.Platform &&
                        !Equals(basedOn, typeof(IOnePageMappable))
                        ? basedOn
                        : null
                    : roles.GetOnePageDerivedType(basedOn);
                _typeResolve = new TypeResolve(roles) { OnePageId = opid };
                var alternatives = knownNames.Count > 0
                    ? PreviewTypeRoles.LookupNames(knownNames)
                    : knownTypes.Select(type => Enumerable.Repeat(type, 1));
                foreach (var alternative in alternatives)
                {
                    var eligible = alternative.Where(type => PreviewTypeRoles.IsConcrete(type) &&
                        (contract is null || type.IsAssignableTo(contract))).ToArray();
                    if (BestImpl is null) BestImpl = localChooseRole(eligible, roles.Portable, BestUI);
                    if (BestUI is null) BestUI = localChooseRole(eligible, roles.Platform, BestImpl);
                    if (BestImpl is not null && BestUI is not null) break;
                }
                if (BestImpl is { } impl) _typeResolve.AllImpls = [impl];
                if (BestUI is { } ui) _typeResolve.AllUIs = [ui];
                _typeResolve.OnePageDerivedType = contract ?? roles.GetOnePageDerivedType(BestUI ?? BestImpl);
                return;

                Type? localChooseRole(Type[] eligible, Type? role, Type? peer)
                {
                    var matches = eligible.Where(type => type.IsAssignableTo(role) &&
                        !roles.IsUnaryConflict(type, peer)).Take(2).ToArray();
                    return matches.Length == 1 ? matches[0] : null;
                }
            }

            string? common = null;
            
            Type?
                knownType,   // From [OnePageTypes], may suggest a preferred derived type.
                keySource;   // Selected arbitration winner; forms the basis for discovery and cache key

            var key = (opid.GetType(), localInitFromUnknownType());

            if (roles.Resolved.TryGetValue(key, out var cached))
            {
                _typeResolve = cached;
            }
            else
            {
                _typeResolve = new TypeResolve(roles)
                {
                    OnePageId = opid,
                    OnePageDerivedType = roles.GetOnePageDerivedType(keySource),
                };
                localInitFromKeySource(keySource);


                if (!string.IsNullOrEmpty(common))
                {
                    if (BestImpl is null)
                    {
                        _typeResolve.AllImpls =
                            roles.Candidates
                            .Where(_ => localStringHeuristicMatch(_.Name, common) &&
                            _.IsAssignableTo(roles.Portable))
                            .ToArray();
                        if (_typeResolve.AllImpls.Length == 1)
                        {
                            BestImpl = _typeResolve.AllImpls.First();
                        }
                    }
                    else _typeResolve.AllImpls = [BestImpl];

                    if (BestUI is null)
                    {
                        _typeResolve.AllUIs =
                            roles.Candidates
                            .Where(_ =>
                                localStringHeuristicMatch(_.Name, common) &&
                                _.IsAssignableTo(roles.Platform))
                            .ToArray();
                        if (_typeResolve.AllUIs.Length == 1)
                        {
                            BestUI = _typeResolve.AllUIs.First();
                        }
                    }
                    else _typeResolve.AllUIs = [BestUI];
                    // cache the result
                    roles.Resolved[key] = _typeResolve;
                }
            }
            // Discovery produces proposals, not a required pair. Framework.PreviewType
            // must get its opportunity to supply or replace either role after this
            // constructor returns. The consuming construction path owns its requirements;
            // OPMappableImpl explicitly permits BestUI to remain null.

            /// <summary>
            /// Determines the best type to anchor discovery by comparing:
            /// - 'known' types from [OnePageTypes] (usually platform-side, authoritative),
            /// - and 'basedOn', the generic constraint supplied by the caller.
            /// 
            /// These represent two potential sources of type identity: one declared via attribute, 
            /// the other inferred from call context. Arbitration is needed when both are present,
            /// as either one may already be concrete or authoritative.
            ///
            /// A singleton [OnePageTypes] declaration remains an anchor for weighting.
            /// 
            /// The more concrete or less-derived type wins and is assigned as 
            /// the 'keySource' Type which is then used to normalize a string key 
            /// (e.g., "Enum.OPTextEntry") for caching and downstream resolution of UI and Impl types.
            /// </summary>
            /// <remarks>
            /// Weighting favors types that are non-null, concrete, and less derived.
            /// The comparison ensures a deterministic tie-breaker when both known and basedOn are valid.
            /// </remarks>
            string localInitFromUnknownType()
            {
                knownType = 
                    knownTypes.Count == 1 
                    ? knownTypes.First() 
                    : null;

                Weight
                    knownTypeWeight = localInitWeightFlags(knownType),
                    basedOnWeight   = localInitWeightFlags(basedOn);

                if((knownTypeWeight & Weight.NotNull) == (basedOnWeight & Weight.NotNull))
                {
                    if (knownTypeWeight == 0)
                    { 
                        throw new NullReferenceException("Operation can't continue due to insufficient RTTI.");
                    }
                    else
                    {
                        if (knownType!.IsAssignableTo(basedOn))
                        {
                            knownTypeWeight |= Weight.IsLessDerived;
                        }
                        if (basedOn!.IsAssignableTo(knownType))
                        {
                            basedOnWeight |= Weight.IsLessDerived;
                        }
                    }
                }

                switch (knownTypeWeight.CompareTo(basedOnWeight))
                {
                    case -1:
                        keySource = basedOn;
                        break;
                    default:
                        keySource = knownType;
                        break;
                }

                Debug.Assert(keySource is not null);

                string key = opid.ToFullKey();
                if (opid.IsAuto())
                {
                    key = key.Split('.').First();
                }
                if (keySource is not null)
                {
                    common = keySource.Name;
                    if (common.EndsWith("Impl", StringComparison.OrdinalIgnoreCase))
                    {
                        common = common.Substring(0, common.Length - 4);
                    }
                    if (keySource.IsInterface)
                    {
                        if (common.StartsWith("I", StringComparison.OrdinalIgnoreCase) && common.Length > 2)
                        {
                            common = common.Substring(1);
                        }
                    }
                    key = $"{key}.{common}";
                }
                return key;
            }

            /// <summary>
            /// Selects the most trustworthy type to anchor discovery by comparing:
            /// - 'known' types from [OnePageTypes] (usually platform-side, authoritative),
            /// - and 'basedOn', the generic constraint supplied by the caller.
            ///
            /// If present, [OnePageDiscoveryHint] is consulted first to resolve names explicitly.
            /// UI and Impl are resolved independently, short-circuiting if a match is found.
            /// If either remains unresolved, fallback logic uses the keySource type.
            ///
            /// The chosen type becomes 'keySource', which is then used to normalize a string key
            /// (e.g., "Enum.OPTextEntry") for caching and downstream resolution.
            /// </summary>
            /// <remarks>
            /// Weighting favors types that are non-null, concrete, and less derived.
            /// The comparison ensures a deterministic tie-breaker when both known and basedOn are valid.
            /// </remarks>
            void localInitFromKeySource(Type? keySource)
            {     
                // Explicit
                var hints = opid.GetType().GetOnePageAttribute<OnePageDiscoveryHintAttribute>();
                if (roles.UseClassDiscoveryHints)
                    hints ??= keySource?.GetOnePageAttribute<OnePageDiscoveryHintAttribute>();
                if (hints is { } dhAttr)
                {
                    foreach (var name in dhAttr.Names)
                    {
                        if (BestImpl is null)
                        {
                            _typeResolve.AllImpls =
                                roles.Candidates
                                .Where(_ => _.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                                            _.IsAssignableTo(roles.Portable))
                                .ToArray();
                            if (_typeResolve.AllImpls.Length == 1)
                                BestImpl = _typeResolve.AllImpls.First();
                        }

                        if (BestUI is null)
                        {
                            _typeResolve.AllUIs =
                                roles.Candidates
                                .Where(_ => _.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                                            _.IsAssignableTo(roles.Platform))
                                .ToArray();
                            if (_typeResolve.AllUIs.Length == 1)
                                BestUI = _typeResolve.AllUIs.First();
                        }
                    }
                }

                Weight keySourceWeight = localInitWeightFlags(keySource);

                if (keySourceWeight.HasFlag(Weight.Concrete))
                {
                    if (BestImpl is null && keySource!.IsAssignableTo(roles.Portable))
                    {
                        BestImpl = keySource;
                    }
                    // 'Not' an else e.g. IOnePageUnary implementer.
                    if (BestUI is null && keySource!.IsAssignableTo(roles.Platform))
                    {
                        BestUI = keySource;
                    }
                }
            }

            bool localStringHeuristicMatch(string name, string common)
            { 
                if(localRunHeuristic())
                {
                    return true;
                }

                // Retry as a OnePageStd version.
                common = common.Replace("OnePageStd", "OnePage").Replace("OnePage", "OnePageStd");
                return localRunHeuristic();

                bool localRunHeuristic()
                {
                    if (name.StartsWith(common, StringComparison.OrdinalIgnoreCase))
                    {
                        switch (name.Substring(common.Length).ToLower())
                        {
                            case "":
                            case "impl":
                                return true; // strings are considered a match.
                            default:
                                break;
                        }
                    }
                    return false;
                }
            }
        }

        private Weight localInitWeightFlags(Type? weightedType)
        {
            Weight weight = 0; 
            if (weightedType is not null)
            {
                weight |= Weight.NotNull;
                if (!weightedType.IsAbstract) weight |= Weight.Concrete;
            }
            return weight;
        }

        [Flags]
        enum Weight
        {
            NotNull       = 0x1,
            IsLessDerived = 0x2,
            Concrete      = 0x4,
        }

        /// <summary>
        /// Retains this request's identity even when the cached type proposals are shared.
        /// </summary>
        public Enum? OnePageId { get; }

        /// <summary>
        ///  Fluent self-raise.
        /// </summary>
        public static PreviewTypeEventArgs Raise(PreviewTypeEventArgs e, bool @throw = false)
        {
            return global::IVSoftware.OnePage.Portable.Mappable.Framework.RaiseEvent(e);
        }

        /// <summary>
        /// Gets the component interface derived from the request's discovery anchor.
        /// </summary>
        public Type? OnePageDerivedType => _typeResolve.OnePageDerivedType;

        /// <summary>
        /// Gets whether the enum member declares ordered alternatives for the requested roles.
        /// </summary>
        public bool HasOrderedCandidates { get; }

        /// <summary>
        /// Gets the platform contract the caller uses to consume the preview result.
        /// </summary>
        public Type PlatformRole => _roles.Platform;

        private readonly PreviewTypeRoles _roles;
        private readonly TypeResolve _typeResolve;

        // End User Dev may choose to override these.
        public Type? BestUI
        {
            get => _typeResolve.BestUI;
            set
            {
                if (_roles.IsUnaryConflict(value, BestImpl))
                {
                    throw new EUDContractException(
                        $"Unary conflict detected between {value?.FullName} and {BestImpl?.FullName}");
                }
                _typeResolve.BestUI = value;
            }
        }

        public Type? BestImpl
        {
            get => _typeResolve.BestImpl;
            set
            {
                if (_roles.IsUnaryConflict(value, BestUI))
                {
                    throw new EUDContractException(
                        $"Unary conflict detected between {value?.FullName} and {BestUI?.FullName}");
                }
                _typeResolve.BestImpl = value;
            }
        }

    }

    public class TypeResolve
    {
        public TypeResolve() : this(PreviewTypeRoles.Canonical) { }

        internal TypeResolve(PreviewTypeRoles roles) => _roles = roles;

        private readonly PreviewTypeRoles _roles;

        public Type? BestUI
        {
            get => _bestUI;
            set
            {
                if (value is null)
                {
                    _bestUI = value;
                }
                else
                {
                    if (value.IsAssignableTo(_roles.Platform))
                    {
                        _bestUI = value;
                    }
                    else
                    {
                        throw new InvalidCastException(
                            $"{nameof(BestUI)} requires {_roles.Platform.Name} received {value.Name}");
                    }
                }
            }
        }
        Type? _bestUI = default;

        public Type? BestImpl
        {
            get => _bestImpl;
            set
            {
                if (value is null)
                {
                    _bestImpl = value;
                }
                else
                {
                    if (value.IsAssignableTo(_roles.Portable))
                    {
                        _bestImpl = value;
                    }
                    else
                    {
                        throw new InvalidCastException(
                            $"{nameof(BestImpl)} requires {_roles.Portable?.Name ?? "a portable role"} received {value.Name}");
                    }
                }
            }
        }

        Type? _bestImpl = default;

        public Type[] AllUIs { get; internal set; } = [];
        public Type[] AllImpls { get; internal set; } = [];
        // Reserved view placeholders are identified without referencing their higher-level assemblies.
        public bool IsValid => 
            BestUI   is not null && BestUI.Name  != "OnePageStdView" &&
            BestImpl is not null && BestImpl.Name != "OnePageStdViewImpl";

        public Enum? OnePageId { get; internal set; }
        public Type? OnePageDerivedType { get; internal set; }
    }

    internal sealed class PreviewTypeRoles(Type? portable, Type platform, Type? unary, Func<Type?, Type?> derivedType, bool classHints = false)
    {
        internal static PreviewTypeRoles Canonical { get; } = new(
            typeof(IOnePagePortableContext), 
            typeof(IOnePagePlatformContext),
            typeof(IOnePageUnary),
            type => type.GetDerivedIMappable());

        internal Type? Portable { get; } = portable;
        internal Type Platform { get; } = platform;
        internal bool UseClassDiscoveryHints { get; } = classHints;
        internal Type? GetOnePageDerivedType(Type? type) => derivedType(type);

        internal ConcurrentDictionary<(Type EnumType, string Key), TypeResolve> Resolved { get; } = new();

        // Common owns inventory. This projection limits naming and hint scans to the caller's roles.
        internal IReadOnlyCollection<Type> Candidates => _candidates.Value;
        private readonly Lazy<Type[]> _candidates = new(() =>
            global::IVSoftware.Portable.Common.Common.TypeCache.Values
                .Where(type => (type.IsAssignableTo(portable) || type.IsAssignableTo(platform)) &&
                    !type.IsAbstract && !type.IsGenericType)
                .ToArray());

        internal static bool IsConcrete(Type type) =>
            type is { IsClass: true, IsAbstract: false, ContainsGenericParameters: false };

        internal static IEnumerable<IEnumerable<Type>> LookupNames(IEnumerable<string> names)
        {
            var inventory = global::IVSoftware.Portable.Common.Common.TypeCache.Values.ToArray();
            foreach (var name in names)
            {
                yield return inventory.Where(type =>
                    string.Equals(type.FullName, name, StringComparison.Ordinal) ||
                    string.Equals(type.Name, name, StringComparison.Ordinal));
            }
        }

        /// <summary>
        /// Detects a lateral pairing where one type implements IOnePageUnary but the other is a different type.
        /// This flags the pathological case where a monolithic UI/Impl type is mixed with a separate counterpart,
        /// which violates OnePage's lateral coherence rules and can cause runtime binding errors.
        /// </summary>
        internal bool IsUnaryConflict(Type? a, Type? b) =>
            a is not null && b is not null && a != b &&
            (a.IsAssignableTo(unary) || b.IsAssignableTo(unary));
    }
}
