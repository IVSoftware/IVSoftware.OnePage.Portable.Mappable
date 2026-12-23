namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class Framework
{
    /// <summary>
    /// Allocates the next value from the shared temporary identity sequence.
    /// </summary>
    /// <remarks>
    /// All enum types share one sequence. A OnePage test epoch temporarily supplies its own.
    /// </remarks>
    public static uint GetAutoIncrementUINT()
    {
        return OnePageTestableEpoch.NextId() ?? _autoIncrementIdValue++;
    }

    internal const uint AutoIncrementSeed = 0x10000000;
    private static uint _autoIncrementIdValue = AutoIncrementSeed;
}
