using Microsoft.UI.Xaml;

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
        /// Matches the WinForms starter's 390 × 700 client size plus its native frame.
        /// </summary>
        internal static void InitializeWindowPlacement(Microsoft.UI.Xaml.Window window)
        {
            var workArea = Microsoft.UI.Windowing.DisplayArea.GetFromWindowId(
                window.AppWindow.Id, Microsoft.UI.Windowing.DisplayAreaFallback.Primary).WorkArea;
            var dpi = GetDpiForWindow(WinRT.Interop.WindowNative.GetWindowHandle(window));
            // WinForms specifies its client size in pixels. Add the standard Windows
            // resize frame and caption rather than scaling the client size a second time.
            var frameWidth = GetSystemMetricsForDpi(32, dpi) + GetSystemMetricsForDpi(92, dpi);
            var frameHeight = GetSystemMetricsForDpi(33, dpi) + GetSystemMetricsForDpi(92, dpi);
            var captionHeight = GetSystemMetricsForDpi(4, dpi);
            var width = Math.Min(390 + 2 * frameWidth, workArea.Width);
            var height = Math.Min(700 + 2 * frameHeight + captionHeight, workArea.Height);
            window.AppWindow.MoveAndResize(new global::Windows.Graphics.RectInt32(
                workArea.X + (workArea.Width - width) / 2,
                workArea.Y + (workArea.Height - height) / 2,
                width, height));
            window.AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "appicon.ico"));
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr window);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern int GetSystemMetricsForDpi(int index, uint dpi);
    }

}

