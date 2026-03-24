using System.Globalization;
using BarberApp.Models;
using BarberApp.Helpers;

namespace BarberApp.Converters
{
    public class ServicesToStringConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is List<ServiceType> services && services.Any())
            {
                return string.Join(", ", services.Select(s => ServiceHelper.GetDisplayName(s)));
            }
            return "Няма услуги";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}