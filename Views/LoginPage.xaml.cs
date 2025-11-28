using Experiencias_Significativas_App.MAUI.ViewModels;

namespace Experiencias_Significativas_App.MAUI.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage(LoginViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        private async void OnForgotPasswordTapped(object sender, TappedEventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(RestorePasswordPage));
        }
    }
}
