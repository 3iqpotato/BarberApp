using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Models
{
    public class Barber
    {
        public string Id { get; set; } = string.Empty;          // Firestore document ID
        public string UserId { get; set; } = string.Empty;      // Връзка към User
        public string DisplayName { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;         // Кратко описание
        public string PhotoUrl { get; set; } = string.Empty;
        public List<ServiceType> OfferedServices { get; set; } = new();
        public bool IsActive { get; set; } = true;
    }
}