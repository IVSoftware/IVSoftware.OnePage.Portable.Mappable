using IVSoftware.OnePage.Portable.Mappable.Staged;

namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class Framework
{
    /// <summary>
    /// Allocates the next value from the shared temporary identity sequence.
    /// </summary>
    /// <remarks>
    /// The sequence is shared across enum types.
    /// </remarks>
    public static uint GetAutoIncrementUINT()
    {
        return _autoIncrementIdValue++;
    }

    private static uint _autoIncrementIdValue = 0x10000000;
}
