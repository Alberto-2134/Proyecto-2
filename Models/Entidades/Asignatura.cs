using System.ComponentModel.DataAnnotations;
using EcosistemaAcademico.Models.Validaciones;

namespace EcosistemaAcademico.Models.Entidades
{
    public class Asignatura
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio")]
        [StringLength(7)]
        [RegularExpression(Reglas.PatronCodigoAsignatura,
            ErrorMessage = "El código debe tener 3 letras, un guion y 3 números (ej.: MAT-101)")]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre {2} y {1} caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "Los créditos deben estar entre {1} y {2}")]
        [Display(Name = "Créditos")]
        public int Creditos { get; set; } = 3;

        [Required(ErrorMessage = "El área es obligatoria")]
        [StringLength(60)]
        [EnCatalogo(nameof(Catalogos.Areas), ErrorMessage = "El área debe ser una de las áreas de estudio de la lista")]
        [Display(Name = "Área de estudio")]
        public string Area { get; set; } = string.Empty;

        // Semestre en el que se imparte
        [Range(Reglas.NivelMinimo, Reglas.NivelMaximo, ErrorMessage = "El semestre debe estar entre {1} y {2}")]
        [Display(Name = "Semestre")]
        public int Nivel { get; set; } = 1;

        [StringLength(500, ErrorMessage = "La descripción no puede tener más de {1} caracteres")]
        [Display(Name = "Descripción")]
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string Descripcion { get; set; } = string.Empty;

        public bool Estado { get; set; } = true;
    }
}
