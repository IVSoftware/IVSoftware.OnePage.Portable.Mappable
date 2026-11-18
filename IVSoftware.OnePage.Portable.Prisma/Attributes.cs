namespace IVSoftware.OnePage.Portable;

/// <summary>
/// Identifies metadata interpreted by the portable OnePage foundation.
/// </summary>
public abstract class OnePageAttribute : Attribute { }

/// <summary>
/// Declares portable contracts or concrete types associated with one enum identity.
/// </summary>
[AttributeUsage(AttributeTargets.Field, Inherited = false)]
public class OnePageTypesAttribute : OnePageAttribute
{
    public OnePageTypesAttribute(Type type, params Type[] types) => Types = new[] { type }.Concat(types).ToArray();
    public IReadOnlyList<Type> Types { get; }
}

/// <summary>
/// Qualifies interfaces and classes for derived implementation discovery.
/// </summary>
[AttributeUsage(AttributeTargets.Interface | AttributeTargets.Class, Inherited = false)]
public class OnePageDerivedTypeAttribute : OnePageAttribute
{
    public OnePageDerivedTypeAttribute(bool value) => Value = value;
    public bool Value { get; }
}

/// <summary>
/// Supplies ordered explicit type names for declaration resolution and optional lateral discovery.
/// </summary>
[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Class, Inherited = true)]
public class OnePageDiscoveryHintAttribute : OnePageAttribute
{
    public OnePageDiscoveryHintAttribute(string primary, params string[] fallbackNames)
    {
        Names = new[] { primary }.Concat(fallbackNames).SelectMany(name => name.Split(','))
            .Select(name => name.Trim()).Where(name => name.Length != 0).ToArray();
    }
    public string[] Names { get; }
}

/// <summary>
/// Marks a binding whose platform peer is preferred when available.
/// </summary>
public class OnePagePlatformPreferredAttribute : OnePageAttribute
{
    public OnePagePlatformPreferredAttribute(string? description = null) { }
}
