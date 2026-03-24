using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Helpers
{
    public static class Constants
    {
        // Firebase конфигурация
        public const string FirebaseApiKey = "AIzaSyAWLDYR2CIwl60a7M2RTtP6YLzc7-GVwt8";
        public const string FirebaseProjectId = "barberapp-6ae6b";
        public const string FirebaseAuthDomain = "barberapp-6ae6b.firebaseapp.com";

        // Firestore REST базов URL — така достигаме базата през HTTP
        public const string FirestoreBaseUrl =
            $"https://firestore.googleapis.com/v1/projects/{FirebaseProjectId}/databases/(default)/documents";

        // Firebase Auth REST URL — за логин и регистрация
        public const string FirebaseAuthUrl =
            $"https://identitytoolkit.googleapis.com/v1/accounts";

        // Работно време — фиксирано за всички фризьори
        public const string WorkDayStart = "09:00";
        public const string WorkDayEnd = "18:00";
        public const int SlotIntervalMinutes = 30;

        // Работни дни
        public static readonly HashSet<DayOfWeek> WorkDays = new()
        {
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday,
            DayOfWeek.Saturday
        };

        // Имена на Firestore колекциите
        public const string UsersCollection = "users";
        public const string BarbersCollection = "barbers";
        public const string AppointmentsCollection = "appointments";
    }
}