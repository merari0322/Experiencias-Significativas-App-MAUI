using System.Text.Json.Serialization;

namespace Experiencias_Significativas_App.MAUI.Models
{
    public class ExperienceListResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nameExperiences")]
        public string NameExperiences { get; set; } = string.Empty;

        [JsonPropertyName("thematicLocation")]
        public string ThematicLocation { get; set; } = string.Empty;

        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("developmenttime")]
        public DateTime Developmenttime { get; set; }
    }
}
