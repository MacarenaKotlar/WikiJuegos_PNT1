using System.ComponentModel.DataAnnotations;

namespace WikiJuegos_PNT1.ViewModels
{
    public class RegistroVM
    {
        [Required(ErrorMessage = "Ingresá un nombre de usuario.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresá una contraseña.")]
        public string Contra { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirmá tu contraseña.")]
        public string ConfirmarContra { get; set; } = string.Empty;
    }
}