using Experiencias_Significativas_App.MAUI.Services;
using Experiencias_Significativas_App.MAUI.Views;

namespace Experiencias_Significativas_App.MAUI
{
    public partial class App : Application
    {
        public App(AppShell appShell)
        {
            InitializeComponent();

            // 🚀 Asignamos el AppShell ya construido por el contenedor de DI
            MainPage = appShell;
        }
    }
}