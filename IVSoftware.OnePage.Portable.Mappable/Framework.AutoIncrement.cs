namespace IVSoftware.OnePage.Portable.Mappable;

public static partial class Framework
{
    /// <summary>
    /// Allocates the next temporary identity from the shared framework owner.
    /// </summary>
    public static uint GetAutoIncrementUINT() => _instance.GetAutoIncrementUINT();
}
