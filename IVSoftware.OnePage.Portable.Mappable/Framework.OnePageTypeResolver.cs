using IVSoftware.OnePage.Portable.Mappable.Events;
using System.Collections.Concurrent;

namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class Framework
{
    /// <summary>
    /// Resolves OnePage lateral types through the preserved OPHW resolver and static preview hook.
    /// </summary>
    /// <remarks>
    /// Common supplies the type inventory. The existing PreviewTypeEventArgs resolver
    /// retains ownership of its declaration, hint, naming and lateral-arbitration rules.
    /// Framework.PreviewType runs before the result returns; construction remains with the caller.
    /// </remarks>
    public static class OnePageTypeResolver
    {
        /// <summary>
        /// Returns the proposed lateral types after application preview has completed.
        /// </summary>
        public static PreviewTypeEventArgs Resolve(Enum opid, Type? basedOn)
            => PreviewTypeEventArgs.Raise(new PreviewTypeEventArgs(opid, basedOn));

        /// <summary>
        /// Previews types for a caller that still constructs its peers through older role contracts.
        /// </summary>
        /// <remarks>
        /// The caller supplies the contracts it can construct. Requests using different
        /// contracts share the PreviewType event but have independent discovery results.
        /// </remarks>
        [Obsolete]
        public static PreviewTypeEventArgs Resolve(
            Enum opid,
            Type? basedOn,
            Type? portableRole,
            Type platformRole,
            Type? unaryRole,
            Func<Type?, Type?> getOnePageDerivedType,
            object? sender = null,
            bool useClassDiscoveryHints = false)
        {
            if (platformRole is null) throw new ArgumentNullException(nameof(platformRole));
            if (getOnePageDerivedType is null) throw new ArgumentNullException(nameof(getOnePageDerivedType));

            var roles = _callerRoles.GetOrAdd(
                (portableRole, platformRole, unaryRole, getOnePageDerivedType, useClassDiscoveryHints),
                key => new PreviewTypeRoles(key.Portable, key.Platform, key.Unary, key.DerivedType, key.ClassHints));
            return Framework.RaiseEvent(sender ?? nameof(Framework), new PreviewTypeEventArgs(opid, basedOn, roles));
        }

        private static readonly ConcurrentDictionary<
            (Type? Portable, Type Platform, Type? Unary, Func<Type?, Type?> DerivedType, bool ClassHints),
            PreviewTypeRoles> _callerRoles = new();
    }
}
