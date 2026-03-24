namespace BarberApp.Views
{
    public partial class BookAppointmentPage : ContentPage
    {
        public BookAppointmentPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//profile");
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//profile");
        }
    }
}