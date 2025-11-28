using Microsoft.Maui.Controls;
using Experiencias_Significativas_App.MAUI.Models;
using Experiencias_Significativas_App.MAUI.Services;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Experiencias_Significativas_App.MAUI.Views
{
    public partial class ExperienceDetailModal : ContentView
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://10.0.2.2:5062/")
        };

        public ExperienceDetailModal()
        {
            InitializeComponent();
        }

        // Método para cargar los datos de la experiencia desde la API
        public async Task LoadExperienceDataAsync(int experienceId)
        {
            try
            {
                // Obtener el token de autenticación desde SecureStorage
                var token = await SecureStorage.GetAsync("auth_token");
                
                if (string.IsNullOrEmpty(token))
                {
                    await Application.Current.MainPage.DisplayAlert("Error", 
                        "No se encontró el token de autenticación", "OK");
                    return;
                }

                // Configurar el header de autorización
                _httpClient.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", token);

                // Llamar al endpoint
                var response = await _httpClient.GetAsync($"api/Experience/{experienceId}/detail");
                
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    await Application.Current.MainPage.DisplayAlert("Error", 
                        $"Error {response.StatusCode}: {error}", "OK");
                    return;
                }

                var json = await response.Content.ReadAsStringAsync();
                var experienceDetail = JsonSerializer.Deserialize<ExperienceDetailResponse>(json, 
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                // Configurar los datos en el modal
                if (experienceDetail != null)
                {
                    TitleLabel.Text = experienceDetail.ExperienceInfo?.NameExperiences ?? "Sin título";
                    InstitutionLabel.Text = experienceDetail.InstitutionInfo?.Name ?? "Sin institución";
                    
                    // Líder (primer líder de la lista)
                    var firstLeader = experienceDetail.ExperienceInfo?.Leaders?.FirstOrDefault();
                    LeaderLabel.Text = firstLeader != null 
                        ? $"{firstLeader.Name} {firstLeader.LastName}" 
                        : "Sin líder";

                    // Departamento (primer departamento)
                    var firstDepartment = experienceDetail.InstitutionInfo?.Departamentes?.FirstOrDefault();
                    DepartmentLabel.Text = firstDepartment?.Name ?? "Sin departamento";

                    // Fecha
                    DateLabel.Text = experienceDetail.ExperienceInfo?.Developmenttime.ToString("dd/MM/yyyy") ?? "Sin fecha";

                    // Municipio (primer municipio)
                    var firstMunicipality = experienceDetail.InstitutionInfo?.Municipalities?.FirstOrDefault();
                    MunicipalityLabel.Text = firstMunicipality?.Name ?? "Sin municipio";

                    // Criterios evaluados
                    var criteriaCount = experienceDetail.CriteriasDetail?.Count ?? 0;
                    CriteriaLabel.Text = criteriaCount > 0 
                        ? $"{criteriaCount} criterios" 
                        : "Sin evaluar";
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", 
                    $"No se pudo cargar la información: {ex.Message}", "OK");
            }
        }

        // Cerrar modal al hacer clic en el overlay
        private void OnOverlayTapped(object sender, EventArgs e)
        {
            this.IsVisible = false;
        }

        // Cerrar modal con el botón de atrás
        private void OnBackClicked(object sender, EventArgs e)
        {
            this.IsVisible = false;
        }
    }
}
