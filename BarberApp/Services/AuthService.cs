using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using BarberApp.Helpers;
using BarberApp.Models;

namespace BarberApp.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly FirebaseService _firebaseService;

        public AuthService(FirebaseService firebaseService)
        {
            _httpClient = new HttpClient();
            _firebaseService = firebaseService;
        }

        // Регистрира нов потребител и го записва в Firestore
        public async Task<(bool Success, string ErrorMessage)> RegisterAsync(
            string displayName, string email, string password, string phone)
        {
            try
            {
                // 1. Създаваме акаунт във Firebase Auth
                var authPayload = new
                {
                    email,
                    password,
                    returnSecureToken = true
                };

                var response = await PostToAuthAsync("signUp", authPayload);

                if (!response.Success)
                    return (false, response.ErrorMessage);

                // 2. Записваме допълнителните данни в Firestore
                var user = new User
                {
                    Id          = response.UserId,
                    DisplayName = displayName,
                    Email       = email,
                    Phone       = phone,
                    IsAdmin     = false,
                    IsBarber    = false,
                    CreatedAt   = DateTime.UtcNow
                };

                _firebaseService.SetAuthToken(response.IdToken);
                await _firebaseService.SetDocumentAsync(
                    Constants.UsersCollection, user.Id, BuildFirestoreUser(user));

                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Грешка при регистрация: {ex.Message}");
            }
        }

        // Логва потребител и връща неговия профил
        public async Task<(bool Success, User? User, string ErrorMessage)> LoginAsync(
            string email, string password)
        {
            try
            {
                var authPayload = new
                {
                    email,
                    password,
                    returnSecureToken = true
                };

                var response = await PostToAuthAsync("signInWithPassword", authPayload);

                if (!response.Success)
                    return (false, null, response.ErrorMessage);

                // Задаваме токена за следващите заявки
                _firebaseService.SetAuthToken(response.IdToken);

                // Взимаме профила от Firestore
                var json = await _firebaseService.GetDocumentAsync(
                    Constants.UsersCollection, response.UserId);

                if (json == null)
                    return (false, null, "Потребителят не е намерен.");

                var user = ParseFirestoreUser(json, response.UserId);
                return (true, user, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, null, $"Грешка при логин: {ex.Message}");
            }
        }

        // Помощен метод — изпраща заявка към Firebase Auth REST API
        private async Task<(bool Success, string UserId, string IdToken, string ErrorMessage)>
            PostToAuthAsync(string endpoint, object payload)
        {
            var url = $"{Constants.FirebaseAuthUrl}:{endpoint}?key={Constants.FirebaseApiKey}";
            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var body = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(body);

            if (!response.IsSuccessStatusCode)
            {
                // Превеждаме Firebase грешките на български
                var errorCode = doc.RootElement
                    .GetProperty("error")
                    .GetProperty("message")
                    .GetString() ?? "UNKNOWN";

                var errorMessage = errorCode switch
                {
                    "EMAIL_EXISTS" => "Този имейл вече е регистриран.",
                    "INVALID_EMAIL" => "Невалиден имейл адрес.",
                    "WEAK_PASSWORD" => "Паролата е твърде слаба.",
                    "EMAIL_NOT_FOUND" => "Няма акаунт с този имейл.",
                    "INVALID_PASSWORD" => "Грешна парола.",
                    "INVALID_LOGIN_CREDENTIALS" => "Грешен имейл или парола.",
                    "TOO_MANY_ATTEMPTS_TRY_LATER" => "Твърде много опити. Опитай по-късно.",
                    _ => "Възникна грешка. Опитай отново."
                };

                return (false, string.Empty, string.Empty, errorMessage);
            }

            var userId = doc.RootElement.GetProperty("localId").GetString() ?? string.Empty;
            var idToken = doc.RootElement.GetProperty("idToken").GetString() ?? string.Empty;

            return (true, userId, idToken, string.Empty);
        }

        // Конвертира User обект към Firestore формат
        private static object BuildFirestoreUser(User user) => new
        {
            fields = new
            {
                displayName = new { stringValue = user.DisplayName },
                email = new { stringValue = user.Email },
                phone = new { stringValue = user.Phone },
                isAdmin = new { booleanValue = user.IsAdmin },
                isBarber = new { booleanValue = user.IsBarber },
                createdAt = new { timestampValue = user.CreatedAt.ToString("o") }
            }
        };

        // Конвертира Firestore JSON към User обект
        private static User ParseFirestoreUser(string json, string userId)
        {
            var doc = JsonDocument.Parse(json);
            var fields = doc.RootElement.GetProperty("fields");

            return new User
            {
                Id          = userId,
                DisplayName = fields.GetProperty("displayName").GetProperty("stringValue").GetString() ?? string.Empty,
                Email       = fields.GetProperty("email").GetProperty("stringValue").GetString() ?? string.Empty,
                Phone       = fields.GetProperty("phone").GetProperty("stringValue").GetString() ?? string.Empty,
                IsAdmin     = fields.GetProperty("isAdmin").GetProperty("booleanValue").GetBoolean(),
                IsBarber    = fields.GetProperty("isBarber").GetProperty("booleanValue").GetBoolean(),
            };
        }
    }
}