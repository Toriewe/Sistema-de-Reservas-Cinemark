using System.ComponentModel.DataAnnotations;

namespace WebCinemark.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ingresa tu usuario.")]
        public string Usuario { get; set; } = "";

        [Required(ErrorMessage = "Ingresa tu contraseña.")]
        [DataType(DataType.Password)]
        public string Contrasena { get; set; } = "";

        public string? ReturnUrl { get; set; }
    }
}
