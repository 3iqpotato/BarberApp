using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Models
{
    public enum ServiceType
    {
        Haircut,         // Подстригване — 30 мин
        Shave,           // Бръснене — 30 мин
        HaircutShave,    // Подстригване + Бръснене — 60 мин
        Coloring,        // Боядисване — 60 мин
        ColoringFull     // Пълно боядисване — 90 мин
    }
}