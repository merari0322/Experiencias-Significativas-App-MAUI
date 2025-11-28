using Microsoft.Maui.Controls;
using Experiencias_Significativas_App.MAUI.ViewModels;
using Experiencias_Significativas_App.MAUI.Services;

namespace Experiencias_Significativas_App.MAUI.Views
{
    public partial class HomePage : ContentPage
    {
        private bool isMenuOpen = false;
        private HomePageViewModel _viewModel;

        public HomePage()
        {
            InitializeComponent();

            // Inicialmente el menú está oculto
            MenuContainer.IsVisible = false;

            // Suscribirse al evento de "Actualizar Contraseña"
            MenuContainer.UpdatePasswordRequested += OnUpdatePasswordRequested;
        }

        private void MenuButton_Clicked(object sender, EventArgs e)
        {
            if (isMenuOpen)
            {
                // Cerrar el men�
                MenuContainer.HideMenu();
                isMenuOpen = false;
            }
            else
            {
                // Abrir el men�
                MenuContainer.ShowMenu();
                isMenuOpen = true;
            }
        }

        // Manejar cuando se solicita cambiar contrase�a desde el men�
        private void OnUpdatePasswordRequested(object sender, EventArgs e)
        {
            // Cerrar el men�
            if (isMenuOpen)
            {
                MenuContainer.HideMenu();
                isMenuOpen = false;
            }

            // Mostrar el modal de cambiar contraseña
            ChangePasswordModalContainer.Show();
        }

        // Manejar clic en el ícono del ojo para mostrar detalle de experiencia
        private async void OnEyeIconTapped(object sender, EventArgs e)
        {
            // Cerrar el menú si está abierto
            if (isMenuOpen)
            {
                MenuContainer.HideMenu();
                isMenuOpen = false;
            }

            // Obtener el ID desde el CommandParameter
            if (sender is Image image && image.GestureRecognizers[0] is TapGestureRecognizer tapGesture)
            {
                if (tapGesture.CommandParameter is int experienceId)
                {
                    // Mostrar el modal
                    ExperienceDetailModalContainer.IsVisible = true;

                    // Cargar los datos desde la API
                    await ExperienceDetailModalContainer.LoadExperienceDataAsync(experienceId);
                }
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Resetear el estado del menú cuando la página aparece
            isMenuOpen = false;
            MenuContainer.IsVisible = false;

            // Inicializar ViewModel si no existe
            if (_viewModel == null)
            {
                var apiService = Handler?.MauiContext?.Services.GetService<ApiService>();
                if (apiService == null)
                {
                    await DisplayAlert("Error", "No se pudo inicializar el servicio API", "OK");
                    return;
                }
                _viewModel = new HomePageViewModel(apiService);
                BindingContext = _viewModel;
            }

            // Cargar experiencias desde la API
            try
            {
                System.Diagnostics.Debug.WriteLine($"🔄 BindingContext establecido: {BindingContext != null}");
                System.Diagnostics.Debug.WriteLine($"🔄 ViewModel es HomePageViewModel: {BindingContext is HomePageViewModel}");
                
                await _viewModel.LoadExperiencesAsync();
                
                System.Diagnostics.Debug.WriteLine($"🔄 Después de cargar - Experiences count: {_viewModel.Experiences?.Count ?? -1}");
                
                // Forzar actualización del binding
                OnPropertyChanged(nameof(BindingContext));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudieron cargar las experiencias: {ex.Message}", "OK");
            }
        }
    }
}