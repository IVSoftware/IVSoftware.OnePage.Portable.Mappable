using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using Android.App;
using Android.Content.PM;
using Android.OS;

namespace IVSoftware.OnePage.Maui.Prisma.Demo
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
    }
}
