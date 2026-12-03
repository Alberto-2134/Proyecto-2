using System.ComponentModel.DataAnnotations;
using EcosistemaAcademico.Models.Validaciones;

namespace EcosistemaAcademico.Models.Entidades
{
    public class Emparejamiento
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un estudiante")]
        [Display(Name = "Estudiante")]
        public int EstudianteId { get; set; }
        public Estudiante? Estudiante { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un tutor")]
        [Display(Name = "Tutor")]
        public int TutorId { get; set; }
        public Tutor? Tutor { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona una asignatura")]
        [Display(Name = "Asignatura")]
        public int AsignaturaId { get; set; }
        public Asignatura? Asignatura { get; set; }

        // Lo calcula el sistema (ver EmparejamientoService)
        [Display(Name = "Puntaje de afinidad")]
        public double PuntajeAfinidad { get; set; }

        [NoFutura]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Required]
        [StringLength(20)]
        [EnCatalogo(nameof(EstadosEmparejamiento))]
        public string Estado { get; set; } = EstadosEmparejamiento.Pendiente;
    }
}
