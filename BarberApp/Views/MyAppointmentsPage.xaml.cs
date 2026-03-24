namespace BarberApp.Views
{
    public partial class MyAppointmentsPage : ContentPage
    {
        public MyAppointmentsPage()
        {
            InitializeComponent();
        }

        private async void OnBookAppointmentClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("bookappointment");
        }
    }
}