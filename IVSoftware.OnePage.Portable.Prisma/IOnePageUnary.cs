using IVSoftware.OnePage.Portable.Attributes;

namespace IVSoftware.OnePage.Portable
{
    // Probationary
    [OnePageDerivedType(false)]
    public interface IOnePageUnary
        : IOnePagePortableContext
        , IOnePagePlatformContext
    {
    }
}
