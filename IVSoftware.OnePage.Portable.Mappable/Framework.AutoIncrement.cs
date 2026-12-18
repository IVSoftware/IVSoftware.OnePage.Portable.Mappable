using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class Framework
{
    /// <summary>
    /// Allocates the next value from OnePage's shared temporary identity sequence.
    /// </summary>
    /// <remarks>
    /// We *could* increment per-type, but deliberately choose not to.
    /// </remarks>
    public static uint GetAutoIncrementUINT()
    {
        return _autoIncrementIdValue++;
    }
    static uint _autoIncrementIdValue = 0x10000000;
}
