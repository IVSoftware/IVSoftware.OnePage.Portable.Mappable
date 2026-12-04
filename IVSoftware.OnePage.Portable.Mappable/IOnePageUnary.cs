using IVSoftware.OnePage.Portable.Mappable.Attributes;

namespace IVSoftware.OnePage.Portable.Mappable
{
    // Probationary
    [OnePageDerivedType(false)]
    public interface IOnePageUnary
        : IOnePagePortableContext
        , IOnePagePlatformContext
    {
    }
}
