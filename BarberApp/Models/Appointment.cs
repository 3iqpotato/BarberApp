using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Models
{
    public class Appointment
    {
        public string Id { get; set; } = string.Empty;
        public string ClientId { get; set; } = string.Empty;    // User.Id на клиента
        public string BarberId { get; set; } = string.Empty;    // Barber.Id
        public ServiceType Service { get; set; }
        public string Date { get; set; } = string.Empty;        // "2026-03-24"
        public string StartTime { get; set; } = string.Empty;   // "09:00"
        public string EndTime { get; set; } = string.Empty;     // "09:30" — изчислява се при запис
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
