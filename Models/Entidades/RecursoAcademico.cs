using System.ComponentModel.DataAnnotations;
using EcosistemaAcademico.Models.Validaciones;

namespace EcosistemaAcademico.Models.Entidades
{
    public class RecursoAcademico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "El título debe tener entre {2} y {1} caracteres")]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [EnCatalogo(nameof(Catalogos.TiposRecurso))]
        public string Tipo { get; set; } = "PDF"; // PDF, Video, Guía...

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona una asignatura")]
        [Display(Name = "Asignatura")]
        public int AsignaturaId { get; set; }
        public Asignatura? Asignatura { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un repositorio")]
        [Display(Name = "Repositorio")]
        public int RepositorioId { get; set; }
        public Repositorio? Repositorio { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona el tutor autor")]
        [Display(Name = "Tutor autor")]
        public int TutorId { get; set; }
        public Tutor? Tutor { get; set; } // autor del recurso

        [Required(ErrorMessage = "El enlace es obligatorio")]
        [StringLength(300, ErrorMessage = "Máximo {1} caracteres")]
        [Url(ErrorMessage = "Escribe un enlace válido que empiece por http:// o https://")]
        [Display(Name = "Enlace")]
        public string UrlRuta { get; set; } = string.Empty;

        [NoFutura]
        [Display(Name = "Fecha de subida")]
        public DateTime FechaSubida { get; set; } = DateTime.Today;

        public bool Estado { get; set; } = true;
    }
}
