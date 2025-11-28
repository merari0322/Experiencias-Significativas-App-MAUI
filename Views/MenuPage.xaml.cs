using Experiencias_Significativas_App.MAUI.Services;
using Microsoft.Maui.Controls;

namespace Experiencias_Significativas_App.MAUI.Views
{
    public partial class MenuPage : ContentView
    {
        private readonly ApiService _apiService;

        public event EventHandler UpdatePasswordRequested;

        public MenuPage()
        {
            InitializeComponent();
            CloseMenuTapRecognizer.Tapped += OnCloseMenuTapped;

            _apiService = new ApiService(new HttpClient());
            LoadUserData();
        }

        private async void OnCloseMenuTapped(object sender, EventArgs e)
        {
            await this.TranslateTo(-300, 0, 250, Easing.CubicIn);
            this.IsVisible = false;
            this.TranslationX = 0;
        }

        private async void OnHomeTapped(object sender, EventArgs e)
        {
            HideMenu();
            await Shell.Current.GoToAsync("//HomePage");
        }

        private async void OnAyudaTapped(object sender, EventArgs e)
        {
            HideMenu();

            try
            {
                await Launcher.OpenAsync("https://tudominio.com/manual.pdf");
            }
            catch (Exception)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "No se pudo abrir la ayuda", "OK");
            }
        }

        private void OnUpdatePasswordTapped(object sender, EventArgs e)
        {
            HideMenu();
            UpdatePasswordRequested?.Invoke(this, EventArgs.Empty);
        }

        private async void OnDashboardPageTapped(object sender, EventArgs e)
        {
            HideMenu();
            await Shell.Current.GoToAsync("//DashboardPage2");
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            HideMenu();

            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Cerrar Sesión",
                "¿Estás seguro que deseas cerrar sesión?",
                "Sí",
                "No");

            if (confirm)
            {
                Preferences.Remove("UserToken");
                Preferences.Remove("UserId");
                Preferences.Remove("UserEmail");

                await Shell.Current.GoToAsync("//LoginPage");
            }
        }

        public async void ShowMenu()
        {
            this.IsVisible = true;
            this.TranslationX = -300;
            await this.TranslateTo(0, 0, 250, Easing.CubicOut);
        }

        public async void HideMenu()
        {
            await this.TranslateTo(-300, 0, 250, Easing.CubicIn);
            this.IsVisible = false;
            this.TranslationX = 0;
        }

        private async void LoadUserData()
        {
            try
            {
                string username = Preferences.Get("username", "");

                if (string.IsNullOrWhiteSpace(username))
                {
                    LblUserName.Text = "Usuario";
                    return;
                }

                var user = await _apiService.GetUserByUsernameAsync(username);

                if (user != null)
                    LblUserName.Text = user.FullName;
                else
                    LblUserName.Text = username;
            }
            catch
            {
                LblUserName.Text = "Error";
            }
        }
    }
}
