using IVSoftware.OnePage.Portable.Events;

namespace IVSoftware.OnePage.Portable;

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
    }
}
