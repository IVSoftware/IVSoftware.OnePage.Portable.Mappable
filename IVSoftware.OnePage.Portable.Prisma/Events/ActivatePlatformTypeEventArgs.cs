using System.Reflection;
using IVSoftware.Portable.Common;

namespace IVSoftware.OnePage.Portable.Events;

/// <summary>
/// Resolves an optional platform peer through Common's maintained loaded-type inventory.
/// </summary>
public sealed class ActivatePlatformTypeEventArgs : EventArgs
{
    public ActivatePlatformTypeEventArgs(IOnePagePortableContext context) : this((object)context) { }

    public ActivatePlatformTypeEventArgs(object implementation)
    {
        var type = implementation.GetType();
        var inventory = PlatformTypeCache;
        var hint = type.GetCustomAttribute<OnePageDiscoveryHintAttribute>();
        if (hint is not null)
        {
            foreach (var name in hint.Names)
            {
                var matches = inventory.Where(candidate => Matches(candidate, name)).ToArray();
                if (matches.Length != 0)
                {
                    Candidates = matches;
                    BestMatch = matches.Length == 1 ? matches[0] : null;
                    break;
                }
            }
        }
        else
        {
            // Heuristically determine base name.
            var name = type.Name.Replace("OnePageStd", "OnePage");
            if (name.EndsWith("Impl", StringComparison.OrdinalIgnoreCase)) name = name.Substring(0, name.Length - 4);
            if (type.IsInterface && name.StartsWith("I", StringComparison.Ordinal) && name.Length > 2) name = name.Substring(1);
            Candidates = inventory.Where(candidate => Matches(candidate, name)).ToArray();
            BestMatch = Candidates.Length == 1 ? Candidates[0] : null;
        }
    }

    public Type[] Candidates { get; private set; } = Array.Empty<Type>();
    public Type? BestMatch { get; set; }

    /// <summary>
    /// Reads Common on every request so later-loaded assemblies participate without another cache.
    /// </summary>
    public static Type[] PlatformTypeCache => "*".GetAppDomainTypes()
        .Where(type => typeof(IOnePagePlatformContext).IsAssignableFrom(type) && IsConcrete(type)).ToArray();

    public static Type[] PortableTypeCache => "*".GetAppDomainTypes()
        .Where(type => typeof(IOnePagePortableContext).IsAssignableFrom(type) && IsConcrete(type)).ToArray();

    private static bool IsConcrete(Type type) => type.IsClass && !type.IsAbstract && !type.ContainsGenericParameters;

    private static bool Matches(Type candidate, string name) => candidate.FullName == name || candidate.Name == name
        || candidate.FullName?.EndsWith("." + name, StringComparison.Ordinal) == true;

}
