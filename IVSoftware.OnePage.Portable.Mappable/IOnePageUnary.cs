using IVSoftware.OnePage.Portable.Mappable.Attributes;
using IVSoftware.Portable.Common.Attributes;

namespace IVSoftware.OnePage.Portable.Mappable
{
    [Probationary]
    public interface IOnePageUnary
        : IOnePageMappable
        , IOnePagePortableContext
        , IOnePagePlatformContext
    {
    }
}
