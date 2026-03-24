using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BarberApp.Models;

namespace BarberApp.Helpers
{
    public static class ServiceHelper
    {
        // Връща колко минути трае дадена услуга
        public static int GetDuration(ServiceType type) => type switch
        {
            ServiceType.Haircut => 30,
            ServiceType.Shave => 30,
            ServiceType.HaircutShave => 60,
            ServiceType.Coloring => 60,
            ServiceType.ColoringFull => 90,
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        // Връща четимото bulgarian име на услугата за показване в UI
        public static string GetDisplayName(ServiceType type) => type switch
        {
            ServiceType.Haircut => "Подстригване",
            ServiceType.Shave => "Бръснене",
            ServiceType.HaircutShave => "Подстригване + Бръснене",
            ServiceType.Coloring => "Боядисване",
            ServiceType.ColoringFull => "Пълно боядисване",
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        // Връща всички услуги като списък — ще ползваме в UI за да покажем dropdown
        public static List<ServiceType> GetAll() =>
            Enum.GetValues<ServiceType>().ToList();
    }
}