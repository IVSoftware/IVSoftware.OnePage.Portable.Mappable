using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
namespace IVSoftware.OnePage.Maui.Prisma.Demo;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new MainPage())
        {
            Title = "OnePage · Hello World"
        };
    }
}
