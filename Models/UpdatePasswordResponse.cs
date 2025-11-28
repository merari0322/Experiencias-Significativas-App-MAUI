namespace Experiencias_Significativas_App.MAUI.Models
{
    public class UpdatePasswordResponse
    {
        public bool Success { get; set; }   // Indica si el cambio fue exitoso
        public string Message { get; set; } // Mensaje del backend (puede ser error o éxito)
    }
}
