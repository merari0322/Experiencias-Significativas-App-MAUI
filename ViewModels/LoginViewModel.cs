using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Experiencias_Significativas_App.MAUI.Models;
using Experiencias_Significativas_App.MAUI.Services;

namespace Experiencias_Significativas_App.MAUI.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        // 🔥 Propiedades CORRECTAS para evitar tu error
        [ObservableProperty]
        private string username;

        [ObservableProperty]
        private string password;

        public LoginViewModel(ApiService api)
        {
            _apiService = api;
        }

        // 🔐 Comando de login
        [RelayCommand]
        private async Task Login()
        {
            try
            {
                var request = new LoginRequest
                {
                    Username = Username,
                    Password = Password
                };

                // Response: ApiResponse<LoginResponse>
                var response = await _apiService.PostAsync<LoginRequest, LoginResponse>(
                    "api/Auth/Login",
                    request
                );

                // Validaciones correctas
                if (response.Success &&
                    response.Data != null &&
                    !string.IsNullOrWhiteSpace(response.Data.Token))
                {
                    var loginData = response.Data;

                    string token = loginData.Token;
                    string userId = loginData.UserId.ToString();

                    // Guardar en SecureStorage
                    await SecureStorage.SetAsync("auth_token", token);
                    await SecureStorage.SetAsync("user_id", userId);

                    // Configurar API con token
                    _apiService.SetAuthToken(token);

                    // Navegar a Dashboard
                    await Shell.Current.GoToAsync("//DashboardPage2");
                }
                else
                {
                    string msg = response?.Message ?? "Usuario o contraseña incorrectos";
                    await Shell.Current.DisplayAlert("Error", msg, "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Error de conexión: {ex.Message}", "OK");
            }
        }
    }
}
