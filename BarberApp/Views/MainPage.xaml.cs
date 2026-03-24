using BarberApp.Models;
using BarberApp.ViewModels;
using Microsoft.Maui.Controls;

namespace BarberApp.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        // Бутон за вход
        private async void OnLoginClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Вход", "Тази функционалност ще бъде налична скоро.", "OK");
        }

        // Бутон за регистрация
        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Регистрация", "Тази функционалност ще бъде налична скоро.", "OK");
        }

        // Бутон за запазване на час
        private async void OnBookAppointmentClicked(object sender, EventArgs e)
        {
            // Навигираме към страницата за записване
            await Shell.Current.GoToAsync("bookappointment");
        }

    }
}