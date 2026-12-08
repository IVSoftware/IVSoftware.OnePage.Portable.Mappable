using IVSoftware.OnePage.Portable.Mappable.Attributes;
using System;
using System.Linq;
using System.Reflection;

/// <summary>
/// Declares a platform property for exchange with its portable peer.
/// </summary>
/// <remarks>
/// Apply to a property on an IOnePageTypeExchangeAbstraction interface.
/// Property names are validated when the attribute is instantiated.
/// </remarks>
/// <typeparam name="T">The portable contract declaring the exchanged property.</typeparam>
public class OnePageTypeExchangeAbstractionAttribute<T> : OnePageAttribute
{
    /// <summary>
    /// Validates the portable property and records its native-binding requirement.
    /// </summary>
    public OnePageTypeExchangeAbstractionAttribute(string propertyName, bool hasNativeBinding)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
        {
            throw new ArgumentException(
                "A portable property name is required.", nameof(propertyName));
        }

        // Interface reflection must explicitly include inherited contracts.
        var contracts = new[] { typeof(T) }.Concat(typeof(T).GetInterfaces());
        var exists = contracts
            .SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            .Any(property =>
                property.Name == propertyName &&
                property.GetIndexParameters().Length == 0 &&
                property.GetMethod?.IsPublic == true &&
                property.SetMethod?.IsPublic == true);

        if (!exists)
        {
            throw new ArgumentException(
                $"'{propertyName}' must name a public, readable, writable instance property on {typeof(T).FullName}.",
                nameof(propertyName));
        }

        PropertyName = propertyName;

        // Metadata only; this does not create a native binding.
        HasNativeBinding = hasNativeBinding;
    }

    /// <summary>
    /// Gets the portable contract declaring the exchanged property.
    /// </summary>
    public Type PortableType => typeof(T);

    /// <summary>
    /// Gets the validated portable property name.
    /// </summary>
    public string PropertyName { get; }

    /// <summary>
    /// Gets whether the exchange requires a native binding.
    /// </summary>
    public bool HasNativeBinding { get; }
}