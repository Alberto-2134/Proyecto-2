using System.ComponentModel.DataAnnotations;
using EcosistemaAcademico.Models.Validaciones;

namespace EcosistemaAcademico.Models.Entidades
{
    public class TutorAsignatura
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un tutor")]
        [Display(Name = "Tutor")]
        public int TutorId { get; set; }
        public Tutor? Tutor { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona una asignatura")]
        [Display(Name = "Asignatura")]
        public int AsignaturaId { get; set; }
        public Asignatura? Asignatura { get; set; }

        [Required(ErrorMessage = "El nivel de dominio es obligatorio")]
        [StringLength(20)]
        [EnCatalogo(nameof(Catalogos.NivelesDominio))]
        [Display(Name = "Nivel de dominio")]
        public string NivelDominio { get; set; } = "Básico";

        [Range(0, 50, ErrorMessage = "Los años de experiencia deben estar entre {1} y {2}")]
        [Display(Name = "Años de experiencia")]
        public int AniosExperiencia { get; set; }

        [NoFutura]
        [Display(Name = "Fecha de asignación")]
        public DateTime FechaAsignacion { get; set; } = DateTime.Today;

        public bool Estado { get; set; } = true;
    }
}
