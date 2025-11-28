using System.Text.Json.Serialization;

namespace Experiencias_Significativas_App.MAUI.Models
{
    public class LoginResponse
    {
        [JsonPropertyName("status")]
        public bool Success { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("data")]
        public LoginData Data { get; set; }
    }

    public class LoginData
    {
        [JsonPropertyName("userId")]
        public int UserId { get; set; }

        [JsonPropertyName("userName")]
        public string UserName { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("token")]
        public string Token { get; set; }
    }
}
