using System.ComponentModel.DataAnnotations;
using EcosistemaAcademico.Models.Validaciones;

namespace EcosistemaAcademico.Models.Entidades
{
    public class Estudiante : Usuario
    {
        [Required(ErrorMessage = "La matrícula es obligatoria")]
        [StringLength(9)]
        [RegularExpression(Reglas.PatronMatricula, ErrorMessage = Reglas.MsgMatricula)]
        [Display(Name = "Matrícula")]
        public string Matricula { get; set; } = string.Empty;

        [Required(ErrorMessage = "La carrera es obligatoria")]
        [StringLength(60)]
        [EnCatalogo(nameof(Catalogos.Carreras), ErrorMessage = "La carrera indicada no existe. Elige una carrera de la lista.")]
        public string Carrera { get; set; } = string.Empty;

        // Semestre que cursa; el máximo depende de la carrera (ver Catalogos.SemestresPorCarrera)
        [Range(Reglas.NivelMinimo, Reglas.NivelMaximo,
            ErrorMessage = "El semestre debe estar entre {1} y {2}")]
        [Display(Name = "Semestre")]
        public int Nivel { get; set; } = 1;

        [Range(Reglas.PromedioMinimo, Reglas.PromedioMaximo,
            ErrorMessage = "El promedio debe estar entre {1} y {2}")]
        public decimal Promedio { get; set; }

        // Lo calcula el sistema a partir de los diagnósticos (riesgo Alto)
        [Display(Name = "Necesita intervención")]
        public bool NecesitaIntervencion { get; set; }
    }
}
