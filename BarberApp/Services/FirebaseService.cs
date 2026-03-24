using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;
using System.Text.Json;
using BarberApp.Helpers;

namespace BarberApp.Services
{
    public class FirebaseService
    {
        private readonly HttpClient _httpClient;
        private string _idToken = string.Empty; // Firebase Auth токен — получава се след логин

        public FirebaseService()
        {
            _httpClient = new HttpClient();
        }

        // Задава токена след успешен логин — нужен за защитени операции
        public void SetAuthToken(string token) => _idToken = token;

        // Взима един документ по колекция и ID
        public async Task<string?> GetDocumentAsync(string collection, string documentId)
        {
            var url = $"{Constants.FirestoreBaseUrl}/{collection}/{documentId}";
            var request = CreateRequest(HttpMethod.Get, url);
            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadAsStringAsync();
        }

        // Взима всички документи от колекция
        public async Task<string?> GetCollectionAsync(string collection)
        {
            var url = $"{Constants.FirestoreBaseUrl}/{collection}";
            var request = CreateRequest(HttpMethod.Get, url);
            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadAsStringAsync();
        }

        // Създава нов документ с автоматично генерирано ID
        public async Task<string?> AddDocumentAsync(string collection, object data)
        {
            var url = $"{Constants.FirestoreBaseUrl}/{collection}";
            var json = JsonSerializer.Serialize(data);
            var request = CreateRequest(HttpMethod.Post, url);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadAsStringAsync();
        }

        // Записва документ с конкретно ID (ако съществува — презаписва)
        public async Task<bool> SetDocumentAsync(string collection, string documentId, object data)
        {
            var url = $"{Constants.FirestoreBaseUrl}/{collection}/{documentId}";
            var json = JsonSerializer.Serialize(data);
            var request = CreateRequest(HttpMethod.Patch, url);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        // Изтрива документ
        public async Task<bool> DeleteDocumentAsync(string collection, string documentId)
        {
            var url = $"{Constants.FirestoreBaseUrl}/{collection}/{documentId}";
            var request = CreateRequest(HttpMethod.Delete, url);
            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        // Помощен метод — създава HTTP заявка с Auth токен ако има такъв
        private HttpRequestMessage CreateRequest(HttpMethod method, string url)
        {
            var request = new HttpRequestMessage(method, url);

            if (!string.IsNullOrEmpty(_idToken))
                request.Headers.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _idToken);

            return request;
        }
    }
}