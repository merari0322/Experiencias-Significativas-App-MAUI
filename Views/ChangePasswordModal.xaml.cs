using Microsoft.Maui.Controls;
using Experiencias_Significativas_App.MAUI.Models;
using Experiencias_Significativas_App.MAUI.Services;
using System.Text.RegularExpressions;

namespace Experiencias_Significativas_App.MAUI.Views
{
    public partial class ChangePasswordModal : ContentView
    {
        private ApiService _apiService;
        private int _currentUserId;

        public ChangePasswordModal()
        {
            InitializeComponent();
            this.IsVisible = false;
        }
        public void Initialize(ApiService apiService, int currentUserId)
        {
            _apiService = apiService;
            _currentUserId = currentUserId;
        }

        // Carga el ID del usuario desde SecureStorage
        private async void LoadUserId()
        {
            try
            {
                string id = await SecureStorage.GetAsync("user_id");
                _currentUserId = int.TryParse(id, out int r) ? r : 0;
            }
            catch
            {
                _currentUserId = 0;
            }
        }

        // -------------------------------
        //      ANIMACIONES DEL MODAL
        // -------------------------------
        public async void Show()
        {
            this.IsVisible = true;
            this.Opacity = 0;
            ModalCard.Scale = 0.8;

            await Task.WhenAll(
                this.FadeTo(1, 250),
                ModalCard.ScaleTo(1, 300, Easing.CubicOut)
            );
        }

        public async void Hide()
        {
            await Task.WhenAll(
                this.FadeTo(0, 200),
                ModalCard.ScaleTo(0.8, 200, Easing.CubicIn)
            );

            this.IsVisible = false;
            ClearFields();
        }

        private void OnCloseClicked(object sender, EventArgs e) => Hide();
        private void OnBackgroundTapped(object sender, EventArgs e) => Hide();

        // -------------------------------
        //    VALIDACIÓN DE CONTRASEÑA
        // -------------------------------
        private void OnPasswordTextChanged(object sender, TextChangedEventArgs e)
        {
            string password = e.NewTextValue ?? "";

            bool hasLength = password.Length >= 8;
            RequirementLength.TextColor = hasLength ? Colors.Green : Color.FromArgb("#666666");

            bool hasUpper = Regex.IsMatch(password, @"[A-Z]");
            bool hasLower = Regex.IsMatch(password, @"[a-z]");
            bool hasNumber = Regex.IsMatch(password, @"\d");

            RequirementCase.TextColor = (hasUpper && hasLower)
                ? Colors.Green
                : Color.FromArgb("#666666");

            RequirementNumber.TextColor = hasNumber ? Colors.Green : Color.FromArgb("#666666");
        }

        // -------------------------------
        //      CAMBIAR CONTRASEÑA
        // -------------------------------
        private async void OnChangePasswordClicked(object sender, EventArgs e)
        {
            string currentPassword = CurrentPasswordEntry.Text?.Trim();
            string newPassword = NewPasswordEntry.Text?.Trim();
            string confirmPassword = ConfirmPasswordEntry.Text?.Trim();

            if (string.IsNullOrEmpty(currentPassword) ||
                string.IsNullOrEmpty(newPassword) ||
                string.IsNullOrEmpty(confirmPassword))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Todos los campos son obligatorios.", "OK");
                return;
            }

            if (newPassword != confirmPassword)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Las contraseñas no coinciden.", "OK");
                return;
            }

            var request = new UpdatePasswordRequest
            {
                UserId = _currentUserId,
                CurrentPassword = currentPassword,
                NewPassword = newPassword,
                ConfirmPassword = confirmPassword
            };

            try
            {
                var result = await _apiService.UpdatePasswordAsync(request);

                if (!result.Success)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", result.Message, "OK");
                    return;
                }

                // 🎉 MENSAJE DE ÉXITO
                await Application.Current.MainPage.DisplayAlert("Éxito", "Tu contraseña fue actualizada correctamente.", "OK");

                // 🔐 LIMPIAR TOKEN Y CERRAR SESIÓN
                _apiService.ClearAuthTokenAndStorage();

                // 🔁 REGRESAR A LOGIN
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
            }
        }

        // -------------------------------
        //        LIMPIAR CAMPOS
        // -------------------------------
        private void ClearFields()
        {
            CurrentPasswordEntry.Text = string.Empty;
            NewPasswordEntry.Text = string.Empty;
            ConfirmPasswordEntry.Text = string.Empty;
        }
    }
}
