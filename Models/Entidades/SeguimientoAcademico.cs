using System.ComponentModel.DataAnnotations;
using EcosistemaAcademico.Models.Validaciones;

namespace EcosistemaAcademico.Models.Entidades
{
    public class SeguimientoAcademico
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un emparejamiento")]
        [Display(Name = "Emparejamiento")]
        public int EmparejamientoId { get; set; }
        public Emparejamiento? Emparejamiento { get; set; }

        [NoFutura]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Range(0, 100, ErrorMessage = "El progreso debe estar entre {1} y {2}")]
        public int Progreso { get; set; } // porcentaje 0 a 100

        [Range(0.0, 100.0, ErrorMessage = "La calificación debe estar entre {1} y {2}")]
        [Display(Name = "Calificación antes")]
        public decimal CalificacionAntes { get; set; }

        [Range(0.0, 100.0, ErrorMessage = "La calificación debe estar entre {1} y {2}")]
        [Display(Name = "Calificación después")]
        public decimal CalificacionDespues { get; set; }

        [StringLength(500, ErrorMessage = "Máximo {1} caracteres")]
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string Observaciones { get; set; } = string.Empty;

        [Display(Name = "Próxima sesión")]
        public DateTime? ProximaSesion { get; set; }
    }
}
