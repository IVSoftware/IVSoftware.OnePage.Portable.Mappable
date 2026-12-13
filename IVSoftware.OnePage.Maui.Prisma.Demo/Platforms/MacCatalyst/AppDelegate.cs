using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using Foundation;

namespace IVSoftware.OnePage.Maui.Prisma.Demo
{
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
