using System.ComponentModel.DataAnnotations;

namespace EcosistemaAcademico.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio")]
        [StringLength(Reglas.CorreoMaximo, ErrorMessage = "El correo no puede tener más de {1} caracteres")]
        [RegularExpression(Reglas.PatronCorreo, ErrorMessage = Reglas.MsgCorreo)]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(Reglas.PasswordMaximo)]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;
    }
}
