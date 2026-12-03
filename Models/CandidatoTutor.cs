namespace EcosistemaAcademico.Models
{
    public class CandidatoTutor
    {
        public int TutorId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Disponibilidad { get; set; } = string.Empty;
        public string NivelDominio { get; set; } = string.Empty;
        public int AniosExperiencia { get; set; }
        public decimal Calificacion { get; set; }
        public int CuposLibres { get; set; }
        public double Puntaje { get; set; }
    }

    /// <summary>Resultado de intentar asignar un tutor automáticamente.</summary>
    public class ResultadoAsignacion
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public string Estudiante { get; set; } = string.Empty;
        public string Asignatura { get; set; } = string.Empty;
        public string? Tutor { get; set; }
        public double? Puntaje { get; set; }
        public int? EmparejamientoId { get; set; }
        public List<CandidatoTutor> Ranking { get; set; } = new();
    }
}
