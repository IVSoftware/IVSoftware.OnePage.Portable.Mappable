using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Common;
using System.Reflection;
using System.Xml.Linq;

namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class PortableFrameworkExtensions
{
    /// <summary>
    /// Evaluates the Boolean result while retaining the strongly typed flags.
    /// </summary>
    public static bool ToBoolean<T>(this Enum? @this, out T @enum)
        where T : struct, Enum
    {
        if (@this is T value)
        {
            @enum = value;
            return @this.ToBoolean();
        }

        @enum = default;
        return false;
    }

    /// <summary>
    /// Uses the exact member's Boolean annotation before resolving individual flags.
    /// </summary>
    /// <remarks>
    /// Without an exact annotation, zero and enums without a policy return false.
    /// Each unannotated or unknown bit contributes false.
    /// </remarks>
    public static bool ToBoolean(this Enum? @this)
    {
        if (@this is null)
            return false;

        var type = @this.GetType();
        bool? DeclaredValue(object value) =>
            Enum.GetName(type, value) is string name
                ? type.GetField(name)?.GetCustomAttribute<OnePageBooleanAttribute>()?.Value
                : null;

        if (DeclaredValue(@this) is bool declared)
            return declared;

        var policy = type.GetCustomAttribute<OnePageBooleanFlagsAttribute>()?.Policy;
        if (policy != OnePageBooleanPolicy.AnyTrueIsTrue &&
            policy != OnePageBooleanPolicy.AnyFalseIsFalse)
            return false;

        // Keep signed high bits within the enum's underlying width.
        ulong bits = @this.GetTypeCode() switch
        {
            TypeCode.SByte => unchecked((byte)Convert.ToSByte(@this)),
            TypeCode.Int16 => unchecked((ushort)Convert.ToInt16(@this)),
            TypeCode.Int32 => unchecked((uint)Convert.ToInt32(@this)),
            TypeCode.Int64 => unchecked((ulong)Convert.ToInt64(@this)),
            _ => Convert.ToUInt64(@this),
        };
        if (bits == 0)
            return false;

        bool anyTrue = policy == OnePageBooleanPolicy.AnyTrueIsTrue;
        while (bits != 0)
        {
            ulong remaining = bits & (bits - 1);
            ulong bit = bits ^ remaining;
            bool value = DeclaredValue(Enum.ToObject(type, bit)) == true;
            if (value == anyTrue)
                return value;
            bits = remaining;
        }
        return !anyTrue;
    }

    /// <summary>
    /// Advances to the next defined enum value, wrapping to the first.
    /// </summary>
    /// <remarks>
    /// Uses Enum.GetValues ordering, rather than declaration order.
    /// Requires a defined current value and at least one member.
    /// </remarks>
    public static T NextMember<T>(this T @this) where T : struct, Enum
    {
        bool isFound = false;
        object? first = null;
        foreach (T value in Enum.GetValues(typeof(T)))
        {
            first = first ?? value;
            if (isFound)
            {
                return value;
            }
            else
            {
                if (Equals(@this, value))
                {
                    isFound = true;
                }
            }
        }
        if (isFound && first is T)
        {
            return (T)first;
        }
        throw new EUDContractException($"Cannot iterate blank-type enum '{typeof(T).Name}'—no members defined.");
    }

    /// <summary>
    /// Advances a nullable enum value, returning default(T) when null.
    /// </summary>
    public static T NextMember<T>(this T? @this) where T : struct, Enum
        => @this is null
        ? default(T)
        : ((T)@this).NextMember(); // Cast to select the non-nullable overload and avoid recursion.

    /// <summary>
    /// Advances a boxed enum value, delegating to onWrap at the end.
    /// </summary>
    /// <remarks>
    /// Uses Enum.GetValues ordering. A final or undefined current value invokes
    /// onWrap with its enum type; the result may belong to a different enum type.
    /// </remarks>
    public static Enum NextMember(this Enum @this, Func<Type, Enum> onWrap)
    {
        var type = @this.GetType();

        bool isFound = false;
        foreach (Enum value in Enum.GetValues(type))
        {
            if (isFound)
                return value;

            if (Equals(@this, value))
                isFound = true;
        }
        return onWrap(type);
    }

    /// <summary>
    /// Retrieves the enum value from the attribute named after the
    /// lowercase enum type, or null if absent or unparseable.
    /// </summary>
    public static TEnum? Attribute<TEnum>(this XElement @this)
        where TEnum : struct, Enum
    {
        var value = @this.Attribute(typeof(TEnum).Name.ToLowerInvariant())?.Value;
        return Enum.TryParse<TEnum>(value, out var member) ? member : null;
    }
}
