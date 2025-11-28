using System.Text.Json.Serialization;

namespace Experiencias_Significativas_App.MAUI.Models
{
    public class LoginRequest
    {
        [JsonPropertyName("username")]
        public string Username { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }
    }
}
