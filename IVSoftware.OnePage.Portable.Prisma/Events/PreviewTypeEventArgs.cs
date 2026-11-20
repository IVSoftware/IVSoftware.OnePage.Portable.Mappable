using IVSoftware.OnePage.Portable;
using IVSoftware.OnePage.Portable.Attributes;
using IVSoftware.OnePage.Portable.Collections;
using IVSoftware.OnePage.Portable.Common;
using IVSoftware.OnePage.Portable.Enums;
using IVSoftware.OnePage.Portable.StdImpl;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using System.ComponentModel;
using System.Diagnostics;
using IOnePageImpl = IVSoftware.OnePage.Portable.IOnePagePortableContext;
using IOnePageUIOR = IVSoftware.OnePage.Portable.IOnePagePlatformContext;
using IOnePageMappableOR = IVSoftware.OnePage.Portable.IOnePageMappable;

// OPHW source: 1eeb18288abd7620f2c878ed5694ec728fe10491, Events/PreviewTypeEventArgs.cs.
// Preserve the resolver's arbitration, comments and resolved-result cache.
// Legacy role names below alias the corresponding Prisma context contracts.
namespace IVSoftware.OnePage.Portable.Events
{
    /// <summary>
    /// Self-raising event that initiates discovery of minimally-derived concrete types.
    /// </summary>
    [Obsolete("NSAF")]
    public class PreviewTypeEventArgs<T>
        : PreviewTypeEventArgs
        where T : IOnePageMappableOR
    {
        static PreviewTypeEventArgs()
        {
            Framework.RegisterEventHandlers(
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
        {


            if (opid is null) throw new ArgumentNullException(nameof(opid));
            if (opid is OnePageReserved) throw new InvalidOperationException(opid.ToFullKey());

            OnePageId = opid;

            string? common = null;
            
            Type?
                knownType,   // From [OnePageTypes], may suggest a preferred derived type.
                keySource;   // Selected arbitration winner; forms the basis for discovery and cache key

            string key = localInitFromUnknownType();

            if (_resolved[key] is { } cached)
            {
                _typeResolve = cached;
            }
            else
            {
                _typeResolve = new TypeResolve
                {
                    OnePageId = opid,
                    DType = keySource.GetDerivedIMappable(),
                };
                localInitFromKeySource(keySource);


                if (!string.IsNullOrEmpty(common))
                {
                    if (BestImpl is null)
                    {
                        _typeResolve.AllImpls =
                            Cache
                            .Where(_ => localStringHeuristicMatch(_.Name, common) &&
                            _.IsAssignableTo(typeof(IOnePageImpl)))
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
                            Cache
                            .Where(_ =>
                                localStringHeuristicMatch(_.Name, common) &&
                                (
                                    _.IsAssignableTo(typeof(IOnePageUIOR))
                                ))
                            .ToArray();
                        if (_typeResolve.AllUIs.Length == 1)
                        {
                            BestUI = _typeResolve.AllUIs.First();
                        }
                    }
                    else _typeResolve.AllUIs = [BestUI];
                    // cache the result
                    _resolved[key] = _typeResolve;
                }
            }
#if DEBUG
            if (_typeResolve.IsValid)
            { }
            else
            {
                if(_typeResolve.BestImpl is null)
                {
                    Debug.Fail($"ADVISORY - Expecting *{common}Impl class that implements {nameof(IOnePageImpl)}.");
                }
                if(_typeResolve.BestUI is null)
                {
                    Debug.Fail($"ADVISORY - Expecting *{common} class that implements {nameof(IOnePageUIOR)}.");
                }
            }
#endif
            /// <summary>
            /// Determines the best type to anchor discovery by comparing:
            /// - 'known' types from [OnePageTypes] (usually platform-side, authoritative),
            /// - and 'basedOn', the generic constraint supplied by the caller.
            /// 
            /// These represent two potential sources of type identity: one declared via attribute, 
            /// the other inferred from call context. Arbitration is needed when both are present,
            /// as either one may already be concrete or authoritative.
            ///
            /// The [OnePageTypes] attribute is allowed to specify multiple concrete types.
            /// In this case, the 'basedOn' argument serves to disambiguate (e.g. IOnePageClickable or IOnePageView).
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
                IReadOnlyList<Type> knownTypes = 
                    opid
                    .GetOnePageAttribute<OnePageTypesAttribute>()?.Types 
                    ?? [];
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
                if(opid.GetType().GetOnePageAttribute<OnePageDiscoveryHintAttribute>() is { } dhAttr)
                {
                    foreach (var name in dhAttr.Names)
                    {
                        if (BestImpl is null)
                        {
                            _typeResolve.AllImpls =
                                Cache
                                .Where(_ => _.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                                            _.IsAssignableTo(typeof(IOnePageImpl)))
                                .ToArray();
                            if (_typeResolve.AllImpls.Length == 1)
                                BestImpl = _typeResolve.AllImpls.First();
                        }

                        if (BestUI is null)
                        {
                            _typeResolve.AllUIs =
                                Cache
                                .Where(_ => _.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                                            _.IsAssignableTo(typeof(IOnePageUIOR)))
                                .ToArray();
                            if (_typeResolve.AllUIs.Length == 1)
                                BestUI = _typeResolve.AllUIs.First();
                        }
                    }
                }

                Weight keySourceWeight = localInitWeightFlags(keySource);

                if (keySourceWeight.HasFlag(Weight.Concrete))
                {
                    if (BestImpl is null && keySource!.IsAssignableTo(typeof(IOnePageImpl)))
                    {
                        BestImpl = keySource;
                    }
                    // 'Not' an else e.g. IOnePageUnary implementer.
                    if (BestUI is null && keySource!.IsAssignableTo(typeof(IOnePageUIOR)))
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
            return global::IVSoftware.OnePage.Portable.Framework.RaiseEvent(e);
        }

        public Type? DType
        {
            get => _typeResolve.DType;
            private set => _typeResolve.DType = value;
        }

        private TypeResolve _typeResolve;


        // End User Dev may choose to override these.
        public Type? BestUI
        {
            get => _typeResolve.BestUI;
            set
            {
                if (value.IsUnaryTypeConflict(BestImpl))
                {
                    throw new EUDContractException(
                        $"Unary conflict detected between {
                            value.ConflictDescriptor(true)  } and {
                            BestImpl.ConflictDescriptor(true)}");
                }
                _typeResolve.BestUI = value;
            }
        }

        public Type? BestImpl
        {
            get => _typeResolve.BestImpl;
            set
            {
                if(value.IsUnaryTypeConflict(BestUI))
                {
                    throw new EUDContractException(
                        $"Unary conflict detected between {
                            value.ConflictDescriptor(true)} and {
                            BestUI.ConflictDescriptor(true)}");
                }
                _typeResolve.BestImpl = value;
            }
        }

        internal static HashSet<Type> Cache
        {
            get
            {
                if (_cache is null)
                {
                    _cache = new HashSet<Type>();

                    foreach (var aspirant in global::IVSoftware.Portable.Common.Common.TypeCache.Values
                            // [Careful]
                            // 'Not' equivalent to IOnePageLateral, even when taken together.
                            .Where(_ =>
                                (_.IsAssignableTo(typeof(IOnePageImpl)) ||
                                 _.IsAssignableTo(typeof(IOnePageUIOR))) &&
                                !_.IsAbstract &&
                                !_.IsGenericType))
                    {
                        _cache.Add(aspirant);
                    }
                }
                return _cache;
            }
        }
        static HashSet<Type>? _cache = null;
        static readonly TolerantDictionary<string, TypeResolve> _resolved = new();
    }

    public class TypeResolve
    {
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
                    if (value.IsAssignableTo(typeof(IOnePageUIOR)))
                    {
                        _bestUI = value;
                    }
                    else
                    {
                        throw new InvalidCastException(
                            $"{nameof(BestUI)} requires {nameof(IOnePageUIOR)} received {value.Name}");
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
                    if (value.IsAssignableTo(typeof(IOnePageImpl)))
                    {
                        _bestImpl = value;
                    }
                    else
                    {
                        throw new InvalidCastException(
                            $"{nameof(BestImpl)} requires {nameof(IOnePageImpl)} received {value.Name}");
                    }
                }
            }
        }

        Type? _bestImpl = default;

        public Type[] AllUIs { get; internal set; } = [];
        public Type[] AllImpls { get; internal set; } = [];
        public bool IsValid => 
            BestUI   is not null && BestUI.Name  != "OnePageStdView" &&
            BestImpl is not null && BestImpl != typeof(OnePageStdViewImpl);

        public Enum? OnePageId { get; internal set; }
        public Type? DType { get; internal set; }
    }

    static class PreviewTypeExtensions
    {
        public static bool IsUnary(this Type? @this) => 
            @this?.IsAssignableTo(typeof(IOnePageUnary)) == true;

        /// <summary>
        /// Detects a lateral pairing where one type implements IOnePageUnary but the other is a different type.
        /// This flags the pathological case where a monolithic UI/Impl type is mixed with a separate counterpart,
        /// which violates OnePage's lateral coherence rules and can cause runtime binding errors.
        /// </summary>
        public static bool IsUnaryTypeConflict(this Type? a, Type? b)
            => (a.IsUnary() || b.IsUnary()) &&
                a is not null && b is not null &&
                a != b;

        public static string ConflictDescriptor(this Type? @this, bool useFullName = false)
            => $"{(useFullName ? @this?.FullName : @this?.Name) ?? "null"} {(@this.IsUnary() ? " : IOnePageUnary" : string.Empty)}";
    }
}
