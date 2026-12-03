using System.ComponentModel.DataAnnotations;
using EcosistemaAcademico.Models.Validaciones;

namespace EcosistemaAcademico.Models.Entidades
{
    public class DiagnosticoAcademico
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un estudiante")]
        [Display(Name = "Estudiante")]
        public int EstudianteId { get; set; }
        public Estudiante? Estudiante { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona una asignatura")]
        [Display(Name = "Asignatura")]
        public int AsignaturaId { get; set; }
        public Asignatura? Asignatura { get; set; }

        [Required(ErrorMessage = "El nivel de riesgo es obligatorio")]
        [StringLength(10)]
        [EnCatalogo(nameof(Catalogos.NivelesRiesgo))]
        [Display(Name = "Nivel de riesgo")]
        public string NivelRiesgo { get; set; } = "Bajo"; // Bajo, Medio, Alto

        [Required(ErrorMessage = "Indica al menos una fortaleza")]
        [StringLength(500, ErrorMessage = "Máximo {1} caracteres")]
        public string Fortalezas { get; set; } = string.Empty;

        [Required(ErrorMessage = "Indica al menos una debilidad")]
        [StringLength(500, ErrorMessage = "Máximo {1} caracteres")]
        public string Debilidades { get; set; } = string.Empty;

        [NoFutura]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [StringLength(500, ErrorMessage = "Máximo {1} caracteres")]
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string Observaciones { get; set; } = string.Empty;
    }
}
