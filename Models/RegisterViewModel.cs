using System.ComponentModel.DataAnnotations;
using EcosistemaAcademico.Models.Validaciones;

namespace EcosistemaAcademico.Models
{
    public class RegisterViewModel
    {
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

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(Reglas.PasswordMaximo, MinimumLength = Reglas.PasswordMinimo,
            ErrorMessage = "La contraseña debe tener al menos {2} caracteres")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirma la contraseña")]
        [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Elige un tipo de cuenta")]
        [EnCatalogo(nameof(Catalogos.RolesRegistro), ErrorMessage = "Tipo de cuenta no válido")]
        public string Rol { get; set; } = Roles.Estudiante;

        // Solo estudiantes (la obligatoriedad se valida en el controlador según el rol)
        [RegularExpression(Reglas.PatronMatricula, ErrorMessage = Reglas.MsgMatricula)]
        [Display(Name = "Matrícula")]
        public string? Matricula { get; set; }

        [EnCatalogo(nameof(Catalogos.Carreras), ErrorMessage = "La carrera indicada no existe. Elige una carrera de la lista.")]
        public string? Carrera { get; set; }

        [Range(Reglas.NivelMinimo, Reglas.NivelMaximo, ErrorMessage = "El semestre debe estar entre {1} y {2}")]
        [Display(Name = "Semestre")]
        public int Nivel { get; set; } = 1;

        // Solo tutores
        [EnCatalogo(nameof(Catalogos.Areas),
            ErrorMessage = "La especialidad debe ser una de las áreas de estudio de la institución")]
        [Display(Name = "Especialidad (área de estudio)")]
        public string? Especialidad { get; set; }

        [StringLength(100, MinimumLength = 5, ErrorMessage = "La disponibilidad debe tener entre {2} y {1} caracteres")]
        public string? Disponibilidad { get; set; }
    }

    public class CambiarPasswordViewModel
    {
        [Required(ErrorMessage = "Escribe tu contraseña actual")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
        public string Actual { get; set; } = string.Empty;

        [Required(ErrorMessage = "Escribe la nueva contraseña")]
        [StringLength(Reglas.PasswordMaximo, MinimumLength = Reglas.PasswordMinimo,
            ErrorMessage = "La contraseña debe tener al menos {2} caracteres")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña")]
        public string Nueva { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirma la nueva contraseña")]
        [Compare(nameof(Nueva), ErrorMessage = "Las contraseñas no coinciden")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar nueva contraseña")]
        public string Confirmar { get; set; } = string.Empty;
    }
}
