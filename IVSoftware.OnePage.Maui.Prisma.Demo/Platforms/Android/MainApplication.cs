using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using Android.App;
using Android.Runtime;

namespace IVSoftware.OnePage.Maui.Prisma.Demo
{
    [Application]
    public class MainApplication : MauiApplication
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
