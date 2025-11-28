// MauiProgram.cs (Código Corregido)

using Experiencias_Significativas_App.MAUI;
using Experiencias_Significativas_App.MAUI.Services;
using Experiencias_Significativas_App.MAUI.ViewModels;
using Experiencias_Significativas_App.MAUI.Views;
using Microsoft.Extensions.Logging;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

        // 1. Servicios Base (Singleton: solo necesitamos una instancia)
        builder.Services.AddSingleton<HttpClient>();
        builder.Services.AddSingleton<ApiService>();

        // 2. Shell Principal (Singleton: el contenedor de la aplicación)
        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddSingleton<App>();

        // 3. Vistas y ViewModels de la Aplicación

        // Login Page (Normalmente Transient, pero Singleton funciona si el estado se maneja bien)
        builder.Services.AddSingleton<LoginViewModel>();
        builder.Services.AddSingleton<LoginPage>();

        // Dashboard Page (Normalmente Singleton ya que es la vista principal después del login)
        builder.Services.AddSingleton<DashboardViewModel>();
        builder.Services.AddSingleton<DashboardPage>();

        // 🚀 VISTAS Y VIEWMODELS DEL MENÚ (DEBEN SER TRANSITORY)
        // Usamos AddTransient<> para que se pueda construir con sus dependencias
        // y para evitar el error XLS0507 si se requiere un constructor con parámetros.
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<MenuPage>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddSingleton<ApiService>();
        builder.Services.AddTransient<MenuPage>();
        builder.Services.AddTransient<RestorePasswordPage>();


#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}