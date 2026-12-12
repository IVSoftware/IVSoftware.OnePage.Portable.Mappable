using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Mappable;

foreach (var name in new[] { "AsTolerantPlatformContext", "AsInsistentPlatformContext" })
{
    var argument = typeof(PortableFrameworkExtensions).GetMethod(name)!.GetGenericArguments().Single();
    if (!argument.IsDefined(typeof(InterfaceOnlyAttribute), false))
        throw new InvalidOperationException("Missing compiled marker: " + name);
}
Console.WriteLine("Verified both InterfaceOnly markers from the package's compiled metadata.");

public sealed class Concrete : OPMappableImpl { }

public static class Witness
{
    public static void Allowed(IOnePageMappable source, Concrete concrete)
    {
        source.AsTolerantPlatformContext();
        source.AsInsistentPlatformContext();
        concrete.AsTolerantPlatformContext<IOnePageMappable>();
        concrete.AsInsistentPlatformContext<IOnePageMappable>();
        Func<IOnePageMappable, IOnePageMappable> method = PortableFrameworkExtensions.AsTolerantPlatformContext;
    }

    public static TInterface Forward<[InterfaceOnly] TInterface>(TInterface source)
        where TInterface : IOnePageMappable => source.AsTolerantPlatformContext();

#if BAD_EXPLICIT
    public static void Bad(Concrete source) => source.AsTolerantPlatformContext<Concrete>();
#elif BAD_INFERRED
    public static void Bad(Concrete source) => source.AsInsistentPlatformContext();
#elif BAD_CAST
    public static IOnePageMappable Bad(Concrete source) => (IOnePageMappable)source.AsTolerantPlatformContext();
#elif BAD_FORWARD
    public static TInterface Bad<TInterface>(TInterface source)
        where TInterface : IOnePageMappable => source.AsInsistentPlatformContext();
#elif BAD_METHOD_GROUP
    public static Func<Concrete, Concrete> Bad() => PortableFrameworkExtensions.AsTolerantPlatformContext<Concrete>;
#endif
}
