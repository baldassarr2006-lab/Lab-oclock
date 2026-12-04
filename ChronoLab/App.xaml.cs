using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace ChronoLab;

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
            Title = "Часы и секундомер",
            Width = 1000,
            Height = 650,
            MinimumWidth = 850,
            MinimumHeight = 560
        };
    }
}
