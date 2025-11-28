using Microsoft.Maui.Controls;
using Experiencias_Significativas_App.MAUI.Services;

namespace Experiencias_Significativas_App.MAUI.Views
{
    public partial class DashboardPage : ContentPage
    {
        private bool isMenuOpen = false;
        private readonly ApiService _apiService;
        private readonly int _currentUserId = 1; // Cambiar por el ID real

        public DashboardPage(ApiService apiService)
        {
            InitializeComponent();

            _apiService = apiService;

            MenuContainer.IsVisible = false;
            MenuContainer.UpdatePasswordRequested += OnUpdatePasswordRequested;
            ChangePasswordModalContainer.Initialize(_apiService, _currentUserId);

        }

        private void MenuButton_Clicked(object sender, EventArgs e)
        {
            if (isMenuOpen)
            {
                MenuContainer.HideMenu();
                isMenuOpen = false;
            }
            else
            {
                MenuContainer.ShowMenu();
                isMenuOpen = true;
            }
        }

        private void OnUpdatePasswordRequested(object sender, EventArgs e)
        {
            if (isMenuOpen)
            {
                MenuContainer.HideMenu();
                isMenuOpen = false;
            }

            ChangePasswordModalContainer.Show();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += (s, e) =>
            {
                if (isMenuOpen)
                {
                    MenuContainer.HideMenu();
                    isMenuOpen = false;
                }
            };

            DashboardScroll.GestureRecognizers.Add(tapGesture);
        }
    }
}
