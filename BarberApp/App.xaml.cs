using BarberApp.Views;
using Microsoft.Maui.Controls;

namespace BarberApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }


    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Използваме AppShell като главна страница
        return new Window(new AppShell());
    }
}