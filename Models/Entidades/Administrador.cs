using System.ComponentModel.DataAnnotations;
using EcosistemaAcademico.Models.Validaciones;

namespace EcosistemaAcademico.Models.Entidades
{
    public class Administrador : Usuario
    {
        [Required(ErrorMessage = "El departamento es obligatorio")]
        [StringLength(60, ErrorMessage = "El departamento no puede tener más de {1} caracteres")]
        public string Departamento { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nivel de acceso es obligatorio")]
        [StringLength(20)]
        [EnCatalogo(nameof(Catalogos.NivelesAcceso))]
        [Display(Name = "Nivel de acceso")]
        public string NivelAcceso { get; set; } = "Total";

        [Required(ErrorMessage = "El cargo es obligatorio")]
        [StringLength(60, ErrorMessage = "El cargo no puede tener más de {1} caracteres")]
        public string Cargo { get; set; } = string.Empty;
    }
}
