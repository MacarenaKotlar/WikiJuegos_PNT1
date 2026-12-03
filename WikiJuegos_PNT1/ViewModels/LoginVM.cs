using System.ComponentModel.DataAnnotations;

namespace WikiJuegos_PNT1.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Ingresá tu nombre de usuario.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresá tu contraseña.")]
        public string Contra { get; set; } = string.Empty;
    }
}