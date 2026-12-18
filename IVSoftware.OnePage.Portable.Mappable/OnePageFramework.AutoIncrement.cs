namespace IVSoftware.OnePage.Portable.Mappable;

internal sealed partial class OnePageFramework
{
    /// <summary>
    /// Allocates the next value from this framework's shared temporary identity sequence.
    /// </summary>
    /// <remarks>
    /// The sequence is shared across enum types.
    /// </remarks>
    public uint GetAutoIncrementUINT()
    {
        return _autoIncrementIdValue++;
    }

    private uint _autoIncrementIdValue = 0x10000000;
}
