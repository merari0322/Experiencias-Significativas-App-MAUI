using Experiencias_Significativas_App.MAUI.Services;
using Experiencias_Significativas_App.MAUI.Views;
using Microsoft.Maui.Storage;

namespace Experiencias_Significativas_App.MAUI
{
    public partial class AppShell : Shell
    {
        public AppShell(ApiService api)
        {
            InitializeComponent();

            FlyoutContent = new MenuPage();
            FlyoutBehavior = FlyoutBehavior.Flyout;

            Routing.RegisterRoute("dashboard", typeof(DashboardPage));
            Routing.RegisterRoute(nameof(RestorePasswordPage), typeof(RestorePasswordPage));

            LoadDynamicMenu(api);
        }

        private async void LoadDynamicMenu(ApiService api)
        {
            string token = await SecureStorage.GetAsync("jwt_token");
            string user = await SecureStorage.GetAsync("user_id");

            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(user))
                await GoToAsync("//LoginPage");
            else
                await GoToAsync("//dashboard");
        }
    }
}
