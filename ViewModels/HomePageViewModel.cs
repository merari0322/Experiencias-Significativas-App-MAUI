using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Experiencias_Significativas_App.MAUI.Models;
using Experiencias_Significativas_App.MAUI.Services;

namespace Experiencias_Significativas_App.MAUI.ViewModels
{
    public class HomePageViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _apiService;
        private bool _isLoading;
        private ObservableCollection<ExperienceListResponse> _experiences;

        public ObservableCollection<ExperienceListResponse> Experiences
        {
            get => _experiences;
            set
            {
                _experiences = value;
                OnPropertyChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public HomePageViewModel(ApiService apiService)
        {
            _apiService = apiService;
            _experiences = new ObservableCollection<ExperienceListResponse>();
        }

        public async Task LoadExperiencesAsync()
        {
            try
            {
                IsLoading = true;
                
                System.Diagnostics.Debug.WriteLine("=================== INICIO LoadExperiencesAsync ===================");
                System.Diagnostics.Debug.WriteLine($"Experiences actual count antes de limpiar: {Experiences?.Count ?? -1}");
                
                Experiences.Clear();
                System.Diagnostics.Debug.WriteLine($"Experiences count después de Clear: {Experiences?.Count ?? -1}");

                System.Diagnostics.Debug.WriteLine("Llamando a la API...");
                var experiences = await _apiService.GetExperienceListAsync();

                System.Diagnostics.Debug.WriteLine($"API respondió con {experiences?.Count ?? 0} experiencias");

                if (experiences != null && experiences.Any())
                {
                    System.Diagnostics.Debug.WriteLine($"✅ Agregando {experiences.Count} experiencias a la colección:");
                    foreach (var exp in experiences)
                    {
                        System.Diagnostics.Debug.WriteLine($"  📝 ID: {exp.Id}");
                        System.Diagnostics.Debug.WriteLine($"  📝 Nombre: '{exp.NameExperiences}'");
                        System.Diagnostics.Debug.WriteLine($"  📝 Tematica: '{exp.ThematicLocation}'");
                        System.Diagnostics.Debug.WriteLine($"  📝 Code: '{exp.Code}'");
                        
                        Experiences.Add(exp);
                        System.Diagnostics.Debug.WriteLine($"  ✅ Agregado. Total en colección: {Experiences.Count}");
                    }
                    
                    System.Diagnostics.Debug.WriteLine($"🎯 Experiences.Count FINAL: {Experiences.Count}");
                    System.Diagnostics.Debug.WriteLine($"🎯 Primera experiencia - Nombre: '{Experiences[0].NameExperiences}'");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ API no devolvió experiencias o devolvió null");
                }
                
                System.Diagnostics.Debug.WriteLine("=================== FIN LoadExperiencesAsync ===================");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ ERROR en LoadExperiencesAsync: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
            finally
            {
                IsLoading = false;
                System.Diagnostics.Debug.WriteLine($"IsLoading = false");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
