using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Models
{
    public class User
    {
        public string Id { get; set; } = string.Empty;           // Firebase UID
        public string DisplayName { get; set; } = string.Empty;  // "Иван Иванов"
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool IsAdmin { get; set; } = false;
        public bool IsBarber { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}