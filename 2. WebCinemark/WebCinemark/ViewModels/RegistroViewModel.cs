using System.ComponentModel.DataAnnotations;

namespace WebCinemark.ViewModels
{
    public class RegistroViewModel
    {
        [Required(ErrorMessage = "Ingresa un usuario.")]
        public string Usuario { get; set; } = "";

        [Required(ErrorMessage = "Ingresa una contraseña.")]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        [DataType(DataType.Password)]
        public string Contrasena { get; set; } = "";

        [Required(ErrorMessage = "Confirma la contraseña.")]
        [Compare(nameof(Contrasena), ErrorMessage = "Las contraseñas no coinciden.")]
        [DataType(DataType.Password)]
        public string ConfirmarContrasena { get; set; } = "";
    }
}