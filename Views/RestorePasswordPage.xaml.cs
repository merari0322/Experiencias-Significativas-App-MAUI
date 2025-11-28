using System;
using Microsoft.Maui.Controls;
using Experiencias_Significativas_App.MAUI.Services;
using System.Net.Http.Json;

namespace Experiencias_Significativas_App.MAUI.Views
{
    public partial class RestorePasswordPage : ContentPage
    {
        private readonly ApiService _apiService;

        public RestorePasswordPage(ApiService apiService)
        {
            InitializeComponent();
            _apiService = apiService;

            // Configurar auto-avance entre campos de código
            Code1Entry.TextChanged += (s, e) => { if (!string.IsNullOrEmpty(e.NewTextValue)) Code2Entry.Focus(); };
            Code2Entry.TextChanged += (s, e) => { if (!string.IsNullOrEmpty(e.NewTextValue)) Code3Entry.Focus(); };
            Code3Entry.TextChanged += (s, e) => { if (!string.IsNullOrEmpty(e.NewTextValue)) Code4Entry.Focus(); };
            Code4Entry.TextChanged += (s, e) => { if (!string.IsNullOrEmpty(e.NewTextValue)) Code5Entry.Focus(); };
            Code5Entry.TextChanged += (s, e) => { if (!string.IsNullOrEmpty(e.NewTextValue)) Code6Entry.Focus(); };
            Code6Entry.TextChanged += (s, e) => { if (!string.IsNullOrEmpty(e.NewTextValue)) NewPasswordEntry.Focus(); };
        }

        /// <summary>
        /// Maneja el clic en el botón "Inicio de sesión" (superior) o en el botón de flecha
        /// para regresar a la página de Login.
        /// </summary>
        private async void OnBackToLoginClicked(object sender, EventArgs e)
        {
            // Usamos PopAsync para navegar hacia atrás en la pila de navegación.
            if (Navigation.NavigationStack.Count > 1)
            {
                await Navigation.PopAsync();
            }
            // Si la página se abrió de forma modal, usa:
            // else
            // {
            //     await Navigation.PopModalAsync();
            // }
        }

        /// <summary>
        /// Maneja el clic en el botón "Enviar código" (Paso 1).
        /// Oculta el Paso 1 y muestra el Paso 2.
        /// </summary>
        private async void OnSendCodeClicked(object sender, EventArgs e)
        {
            try
            {
                var email = EmailEntry.Text?.Trim();

                if (string.IsNullOrWhiteSpace(email))
                {
                    await DisplayAlert("Error", "Por favor ingresa tu correo electrónico", "OK");
                    return;
                }

                // Crear el objeto de solicitud con la estructura correcta
                var request = new { Email = email };

                System.Diagnostics.Debug.WriteLine($"Enviando email: {email}");
                System.Diagnostics.Debug.WriteLine($"Request JSON: {System.Text.Json.JsonSerializer.Serialize(request)}");

                // Llamada a la API para enviar el código
                await _apiService.PostAsync<object, object>(
                    "api/User/forgot-password",
                    request
                );

                await DisplayAlert("Éxito", "Código enviado a tu correo electrónico", "OK");
                Step1Content.IsVisible = false;
                Step2Content.IsVisible = true;
            }
            catch (HttpRequestException httpEx)
            {
                System.Diagnostics.Debug.WriteLine($"HTTP Error: {httpEx.Message}");
                await DisplayAlert("Error", $"Error de conexión: {httpEx.Message}", "OK");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                await DisplayAlert("Error", $"No se pudo enviar el código: {ex.Message}", "OK");
            }
        }

        /// <summary>
        /// Maneja el clic en el botón Atrás (flecha) en el Paso 2.
        /// Oculta el Paso 2 y muestra el Paso 1.
        /// </summary>
        private void OnBackToStep1Clicked(object sender, EventArgs e)
        {
            Step1Content.IsVisible = true;  // Muestra el Contenido del Paso 1
            Step2Content.IsVisible = false; // Oculta el Contenido del Paso 2
        }

        /// <summary>
        /// Maneja el clic en el botón "Cambiar contraseña" (Paso 2).
        /// </summary>
        private async void OnChangePasswordClicked(object sender, EventArgs e)
        {
            try
            {
                var email = EmailEntry.Text?.Trim();

                // Concatenar todos los dígitos del código (6 dígitos)
                var code1 = Code1Entry.Text?.Trim() ?? "";
                var code2 = Code2Entry.Text?.Trim() ?? "";
                var code3 = Code3Entry.Text?.Trim() ?? "";
                var code4 = Code4Entry.Text?.Trim() ?? "";
                var code5 = Code5Entry.Text?.Trim() ?? "";
                var code6 = Code6Entry.Text?.Trim() ?? "";
                var code = $"{code1}{code2}{code3}{code4}{code5}{code6}";

                var newPassword = NewPasswordEntry.Text?.Trim();

                if (string.IsNullOrWhiteSpace(email))
                {
                    await DisplayAlert("Error", "Email no encontrado. Por favor regresa al paso 1.", "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(code) || code.Length != 6)
                {
                    await DisplayAlert("Error", "Por favor ingresa el código de 6 dígitos completo", "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 3)
                {
                    await DisplayAlert("Error", "Por favor ingresa una contraseña válida (mínimo 3 caracteres)", "OK");
                    return;
                }

                System.Diagnostics.Debug.WriteLine($"Reset password - Email: {email}, Code: {code}");

                // Llamada a la API para cambiar la contraseña
                await _apiService.PostAsync<object, object>(
                    "api/User/reset-password",
                    new { Email = email, Code = code, NewPassword = newPassword }
                );

                // Si no lanza excepción, fue exitoso
                await DisplayAlert("Éxito", "Tu contraseña ha sido actualizada correctamente", "OK");
                Step2Content.IsVisible = false;
                Step3Content.IsVisible = true;
            }
            catch (HttpRequestException httpEx)
            {
                System.Diagnostics.Debug.WriteLine($"HTTP Error: {httpEx.Message}");

                // Verificar si es un error de código inválido o expirado
                if (httpEx.Message.Contains("inválido") || httpEx.Message.Contains("expirado"))
                {
                    await DisplayAlert("Error", "El código ingresado es inválido o ha expirado. Solicita un nuevo código.", "OK");
                }
                else
                {
                    await DisplayAlert("Error", $"Error al cambiar la contraseña: {httpEx.Message}", "OK");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                await DisplayAlert("Error", $"No se pudo cambiar la contraseña: {ex.Message}", "OK");
            }
        }

        // Asegúrate de que los otros métodos (OnBackToLoginClicked, OnSendCodeClicked, OnBackToStep1Clicked) 
        // y el constructor sigan siendo los mismos que te proporcioné anteriormente.
    }
}