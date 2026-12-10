using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.Common;

namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class PortableFrameworkExtensions
{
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
}
