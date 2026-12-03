using System.ComponentModel.DataAnnotations;

namespace EcosistemaAcademico.Models.Entidades
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(Reglas.NombreMaximo, MinimumLength = Reglas.NombreMinimo,
            ErrorMessage = "El nombre debe tener entre {2} y {1} caracteres")]
        [RegularExpression(Reglas.PatronNombre, ErrorMessage = Reglas.MsgNombre)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(Reglas.NombreMaximo, MinimumLength = Reglas.NombreMinimo,
            ErrorMessage = "El apellido debe tener entre {2} y {1} caracteres")]
        [RegularExpression(Reglas.PatronNombre, ErrorMessage = Reglas.MsgNombre)]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [StringLength(Reglas.CorreoMaximo, ErrorMessage = "El correo no puede tener más de {1} caracteres")]
        [RegularExpression(Reglas.PatronCorreo, ErrorMessage = Reglas.MsgCorreo)]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = string.Empty;

        [StringLength(100)]
        public string PasswordHash { get; set; } = string.Empty;

        [StringLength(20)]
        public string Rol { get; set; } = string.Empty; // Estudiante, Tutor, Administrador

        [Display(Name = "Fecha de registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public bool Estado { get; set; } = true;
    }
}
