namespace EcosistemaAcademico.Models
{
    public class PanelTutorViewModel
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public string Disponibilidad { get; set; } = string.Empty;
        public decimal Calificacion { get; set; }
        public int Capacidad { get; set; }
        public int Vigentes { get; set; }
        public int Finalizados { get; set; }
        public int TotalRecursos { get; set; }
        public DateTime? ProximaSesion { get; set; }
        public List<string> Asignaturas { get; set; } = new();

        public List<EstudianteTutorado> Pendientes { get; set; } = new();
        public List<EstudianteTutorado> Activos { get; set; } = new();
        public List<EstudianteTutorado> Finalizadas { get; set; } = new();
    }

    public class EstudianteTutorado
    {
        public int EmparejamientoId { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string Estudiante { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
        public string Carrera { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Asignatura { get; set; } = string.Empty;
        public string? NivelRiesgo { get; set; }
        public string? Debilidades { get; set; }
        public double Afinidad { get; set; }
        public DateTime Fecha { get; set; }
        public int Progreso { get; set; }
        public decimal? CalificacionInicial { get; set; }
        public decimal? CalificacionActual { get; set; }
        public DateTime? ProximaSesion { get; set; }
        public int Sesiones { get; set; }
    }
}
