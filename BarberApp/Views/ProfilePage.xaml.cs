namespace BarberApp.Views
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Вход", "Тази функционалност ще бъде налична скоро.", "OK");
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Регистрация", "Тази функционалност ще бъде налична скоро.", "OK");
        }
    }
}