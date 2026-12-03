namespace EcosistemaAcademico.Models
{
    /// <summary>Clases CSS de Bootstrap para los distintos estados (usadas en las vistas).</summary>
    public static class Ui
    {
        public static string BadgeEmparejamiento(string estado) => estado switch
        {
            EstadosEmparejamiento.Activo => "bg-success",
            EstadosEmparejamiento.Pendiente => "bg-warning text-dark",
            EstadosEmparejamiento.Finalizado => "bg-primary",
            _ => "bg-secondary"
        };

        public static string BadgeRiesgo(string? riesgo) => riesgo switch
        {
            "Alto" => "bg-danger",
            "Medio" => "bg-warning text-dark",
            "Bajo" => "bg-success",
            _ => "bg-light text-secondary"
        };

        public static string BadgeActivo(bool activo) => activo ? "bg-success" : "bg-secondary";

        /// <summary>Iniciales para el avatar (ej. "María Santos" → "MS").</summary>
        public static string Iniciales(string? nombre, string? apellido = null) =>
            string.Concat($"{nombre} {apellido}".Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Take(2).Select(p => char.ToUpper(p[0])));
    }
}
