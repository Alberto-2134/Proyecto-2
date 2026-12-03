using System.ComponentModel.DataAnnotations;
using EcosistemaAcademico.Models.Validaciones;

namespace EcosistemaAcademico.Models.Entidades
{
    public class Repositorio
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre {2} y {1} caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La sede es obligatoria")]
        [StringLength(60, ErrorMessage = "Máximo {1} caracteres")]
        public string Sede { get; set; } = string.Empty;

        [Required(ErrorMessage = "La ubicación es obligatoria")]
        [StringLength(100, ErrorMessage = "Máximo {1} caracteres")]
        [Display(Name = "Ubicación")]
        public string Ubicacion { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [EnCatalogo(nameof(Catalogos.TiposRepositorio))]
        public string Tipo { get; set; } = "Local"; // Local, Nube, Departamental

        [Range(1, 100000, ErrorMessage = "La capacidad debe estar entre {1} y {2} GB")]
        [Display(Name = "Capacidad (GB)")]
        public int CapacidadGB { get; set; }

        public bool Estado { get; set; } = true;

        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un administrador")]
        [Display(Name = "Administrador responsable")]
        public int AdministradorId { get; set; }
        public Administrador? Administrador { get; set; }
    }
}
