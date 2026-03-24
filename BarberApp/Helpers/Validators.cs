using BarberApp.Helpers;
using BarberApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BarberApp.Helpers
{
    public static class Validators
    {
        // Проверява дали имейлът е валиден формат (example@mail.com)
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return Regex.IsMatch(email.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase);
        }

        // Паролата трябва да е поне 6 символа, да съдържа цифра и буква
        public static bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            if (password.Length < 6)
                return false;

            bool hasLetter = password.Any(char.IsLetter);
            bool hasDigit = password.Any(char.IsDigit);

            return hasLetter && hasDigit;
        }

        // Проверява дали телефонът е валиден български номер
        // Примери: 0888123456, +359888123456
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            return Regex.IsMatch(phone.Trim(),
                @"^(\+359|0)[0-9]{9}$");
        }

        // Проверява дали поле не е празно (за имена и т.н.)
        public static bool IsNotEmpty(string value) =>
            !string.IsNullOrWhiteSpace(value);

        // Връща съобщение за грешка за паролата — показваме го в UI
        public static string GetPasswordError(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "Паролата е задължителна.";

            if (password.Length < 6)
                return "Паролата трябва да е поне 6 символа.";

            if (!password.Any(char.IsLetter))
                return "Паролата трябва да съдържа поне една буква.";

            if (!password.Any(char.IsDigit))
                return "Паролата трябва да съдържа поне една цифра.";

            return string.Empty;
        }
    }
}
