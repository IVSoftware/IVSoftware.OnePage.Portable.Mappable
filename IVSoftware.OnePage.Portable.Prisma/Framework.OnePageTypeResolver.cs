using System.Reflection;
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
    }
}
