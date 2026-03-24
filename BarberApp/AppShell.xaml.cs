using BarberApp.Views;
using Microsoft.Maui.Controls;

namespace BarberApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Регистрираме маршрутите за навигация
        Routing.RegisterRoute("bookappointment", typeof(BookAppointmentPage));
    }
}