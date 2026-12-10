using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using Microsoft.UI.Windowing;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace IVSoftware.OnePage.Maui.Prisma.Demo.WinUI
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.InitializeComponent();
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        /// <summary>
        /// Centers a DPI-scaled 360 × 640 client viewport on the window's display.
        /// </summary>
        internal static void InitializeWindowPlacement(Microsoft.UI.Xaml.Window window)
        {
            window.Activate();

            IntPtr hWnd = WinRT.Interop.WindowNative.GetWindowHandle(window);
            var winId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
            var display = DisplayArea.GetFromWindowId(winId, DisplayAreaFallback.Primary);
            var appWindow = AppWindow.GetFromWindowId(winId);
            var workArea = display.WorkArea;
            const int viewportWidth = 360;
            const int viewportHeight = 640;

            var scale = GetDpiForWindow(hWnd) / (double)USER_DEFAULT_SCREEN_DPI;
            if (scale <= 0)
                scale = 1;

            // MAUI uses device-independent units; AppWindow uses physical pixels.
            var clientWidth = (int)Math.Round(viewportWidth * scale);
            var clientHeight = (int)Math.Round(viewportHeight * scale);

            appWindow.ResizeClient(new(clientWidth, clientHeight));
            appWindow.Move(new(
                workArea.X + (workArea.Width - appWindow.Size.Width) / 2,
                workArea.Y + (workArea.Height - appWindow.Size.Height) / 2));
            appWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "appicon.ico"));
        }

        private const int USER_DEFAULT_SCREEN_DPI = 96;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr window);
    }

}

