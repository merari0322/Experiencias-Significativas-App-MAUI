using Experiencias_Significativas_App.MAUI.Models;
using System.Net.Http.Json;
using System.Text.Json;
using System.Net.Http.Headers;

namespace Experiencias_Significativas_App.MAUI.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;
        private const string BaseUrl = "http://10.0.2.2:5062/";
        private string? _authToken;

        private readonly JsonSerializerOptions _options =
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        public ApiService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri(BaseUrl);
        }

        // --- MANEJO DEL TOKEN JWT ---

        public void SetAuthToken(string token)
        {
            _authToken = token;
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public void ClearAuthTokenAndStorage()
        {
            _http.DefaultRequestHeaders.Authorization = null;
            _authToken = null;
            SecureStorage.Remove("auth_token");
            SecureStorage.Remove("user_id");
        }

        public async Task InitializeAuthAsync()
        {
            var savedToken = await SecureStorage.GetAsync("auth_token");

            if (!string.IsNullOrEmpty(savedToken))
            {
                SetAuthToken(savedToken);
            }
        }

        // --- POST GENÉRICO ---
        public async Task<TResponse> PostAsync<TRequest, TResponse>(string uri, TRequest data)
        {
            var response = await _http.PostAsJsonAsync(uri, data);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Error {(int)response.StatusCode}: {json}");

            return JsonSerializer.Deserialize<TResponse>(json, _options);
        }

        // --- GET GENÉRICO ---
        public async Task<TResponse> GetAsync<TResponse>(string uri)
        {
            System.Diagnostics.Debug.WriteLine($"🌐 GET Request: {_http.BaseAddress}{uri}");
            
            var response = await _http.GetAsync(uri);
            
            System.Diagnostics.Debug.WriteLine($"📡 Response Status: {response.StatusCode}");

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"📦 Response JSON: {jsonString}");
                
                var result = await response.Content.ReadFromJsonAsync<TResponse>(_options);
                
                if (result is System.Collections.IEnumerable enumerable)
                {
                    int count = 0;
                    foreach (var item in enumerable) count++;
                    System.Diagnostics.Debug.WriteLine($"📊 Collection items count: {count}");
                }
                
                return result ?? Activator.CreateInstance<TResponse>();
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"❌ Error Response: {error}");
                throw new HttpRequestException($"Error {response.StatusCode}: {error}");
            }
        }

        // --- PUT GENÉRICO ---
        public async Task<TResponse> PutAsync<TRequest, TResponse>(string uri, TRequest data)
        {
            var response = await _http.PutAsJsonAsync(uri, data);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Error {(int)response.StatusCode}: {json}");

            return JsonSerializer.Deserialize<TResponse>(json, _options);
        }

        // --- ACTUALIZAR CONTRASEÑA ---
        public async Task<UpdatePasswordResponse> UpdatePasswordAsync(UpdatePasswordRequest request)
        {
            return await PutAsync<UpdatePasswordRequest, UpdatePasswordResponse>(
                "api/Auth/UpdatePassword", request);
        }

        // --- OBTENER DETALLE DE EXPERIENCIA ---
        public async Task<ExperienceDetailResponse> GetExperienceDetailAsync(int experienceId)
        {
            return await GetAsync<ExperienceDetailResponse>(
                $"api/Experience/{experienceId}/detail");
        }

        // --- OBTENER LISTA DE EXPERIENCIAS ---
        public async Task<List<ExperienceListResponse>> GetExperienceListAsync()
        {
            return await GetAsync<List<ExperienceListResponse>>("api/Experience/List");
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            var response = await _http.GetAsync($"api/User/{username}");

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<User>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

    }
}
