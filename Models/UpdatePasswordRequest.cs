namespace Experiencias_Significativas_App.MAUI.Models
{
    public class UpdatePasswordRequest
    {
        public int UserId { get; set; }               // ID del usuario logueado
        public string CurrentPassword { get; set; }   // Contraseña actual
        public string NewPassword { get; set; }       // Nueva contraseña
        public string ConfirmPassword { get; set; }   // Confirmación de la nueva contraseña
    }
}
