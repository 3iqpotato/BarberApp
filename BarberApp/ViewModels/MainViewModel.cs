using System.Collections.ObjectModel;
using BarberApp.Models;
using BarberApp.Helpers;

namespace BarberApp.ViewModels
{
    public class MainViewModel
    {
        public ObservableCollection<Barber> Barbers { get; set; }

        public MainViewModel()
        {
            Barbers = new ObservableCollection<Barber>();

            // Добавяме примерни данни
            var barber1 = new Barber
            {
                Id = "1",
                DisplayName = "Иван Иванов",
                Bio = "Професионален фризьор с 10 години опит. Специалист по мъжки прически.",
                PhotoUrl = "barber1.png",
                IsActive = true,
                OfferedServices = new List<ServiceType>
                {
                    ServiceType.Haircut,
                    ServiceType.Shave,
                    ServiceType.HaircutShave
                }
            };

            var barber2 = new Barber
            {
                Id = "2",
                DisplayName = "Мария Петрова",
                Bio = "Специалист по дамски прически и боядисване. Креативен подход.",
                PhotoUrl = "barber2.png",
                IsActive = true,
                OfferedServices = new List<ServiceType>
                {
                    ServiceType.Haircut,
                    ServiceType.Coloring,
                    ServiceType.ColoringFull
                }
            };

            var barber3 = new Barber
            {
                Id = "3",
                DisplayName = "Георги Димитров",
                Bio = "Млад и амбициозен фризьор. Следва последните тенденции.",
                PhotoUrl = "barber3.png",
                IsActive = true,
                OfferedServices = new List<ServiceType>
                {
                    ServiceType.Haircut,
                    ServiceType.Shave
                }
            };

            Barbers.Add(barber1);
            Barbers.Add(barber2);
            Barbers.Add(barber3);
        }
    }
}