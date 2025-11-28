using CommunityToolkit.Mvvm.ComponentModel; // 💡 Para ObservableObject
using CommunityToolkit.Mvvm.Input; // 💡 Para RelayCommand
using Microsoft.Maui.Controls; // 💡 Para Shell.Current
using System.Threading.Tasks;

namespace Experiencias_Significativas_App.MAUI.ViewModels
{
    // 💡 CRÍTICO: Debe ser 'partial' y heredar de ObservableObject
    public partial class DashboardViewModel : ObservableObject
    {
        // Constructor, puedes inyectar ApiService aquí si lo necesitas para otras llamadas
        public DashboardViewModel()
        {
            // Inicialización si es necesaria
        }

        [RelayCommand]
        private Task OpenFlyout()
        {
            // 💡 Esta línea abre el menú lateral (Flyout) del Shell
            Shell.Current.FlyoutIsPresented = true;

            return Task.CompletedTask;
        }

        // ==========================================================
        // ➡️ PROPIEDADES DE DATOS (Para 'Juan perez', 25%, etc.) ⬅️
        // ==========================================================

        // Puedes agregar ObservableProperties aquí para enlazar los datos dinámicamente
        [ObservableProperty]
         private string _userName = "Juan Perez";

        [ObservableProperty]
        private string _userRole = "Administrador";
    }
}