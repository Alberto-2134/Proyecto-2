using System.ComponentModel.DataAnnotations;
using EcosistemaAcademico.Models.Validaciones;

namespace EcosistemaAcademico.Models.Entidades
{
    public class Tutor : Usuario
    {
        // Solo se admiten las áreas de estudio de la institución
        [Required(ErrorMessage = "La especialidad es obligatoria")]
        [StringLength(60)]
        [EnCatalogo(nameof(Catalogos.Areas),
            ErrorMessage = "La especialidad debe ser una de las áreas de estudio de la institución")]
        [Display(Name = "Especialidad (área de estudio)")]
        public string Especialidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "La disponibilidad es obligatoria")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "La disponibilidad debe tener entre {2} y {1} caracteres")]
        public string Disponibilidad { get; set; } = string.Empty;

        [Range(0.0, 5.0, ErrorMessage = "La calificación debe estar entre {1} y {2}")]
        [Display(Name = "Calificación promedio (0 a 5)")]
        public decimal CalificacionPromedio { get; set; }

        [Range(1, 10, ErrorMessage = "La capacidad debe estar entre {1} y {2} estudiantes")]
        [Display(Name = "Capacidad máxima de estudiantes")]
        public int CapacidadMaxima { get; set; } = 3;
    }
}
