namespace EcosistemaAcademico.Models
{
    /// <summary>
    /// Listas de valores permitidos. Los formularios muestran estas opciones
    /// y el servidor rechaza cualquier valor que no esté aquí.
    /// Para añadir una carrera o un área basta con agregarla a la lista.
    /// </summary>
    public static class Catalogos
    {
        // Áreas de estudio: clasifican las asignaturas y son las únicas
        // especialidades que puede tener un tutor.
        public static readonly string[] Areas =
        {
            "Administración",
            "Ciencias",
            "Ciencias Sociales",
            "Derecho",
            "Educación",
            "Informática",
            "Ingeniería",
            "Lenguas",
            "Matemática",
            "Salud"
        };

        // Duración de cada carrera en semestres (como en las universidades dominicanas).
        // El semestre de un estudiante no puede pasar de la duración de su carrera.
        public static readonly IReadOnlyDictionary<string, int> SemestresPorCarrera = new Dictionary<string, int>
        {
            ["Administración"] = 8,
            ["Contabilidad"] = 8,
            ["Derecho"] = 10,
            ["Educación"] = 8,
            ["Enfermería"] = 8,
            ["Informática"] = 8,
            ["Ingeniería Civil"] = 10,
            ["Ingeniería Industrial"] = 10,
            ["Medicina"] = 12,
            ["Mercadeo"] = 8,
            ["Psicología"] = 8
        };

        public static readonly string[] Carreras = SemestresPorCarrera.Keys.ToArray();

        /// <summary>Semestres que dura la carrera (0 si no existe).</summary>
        public static int DuracionCarrera(string? carrera) =>
            carrera != null && SemestresPorCarrera.TryGetValue(carrera, out var n) ? n : 0;

        public static readonly string[] NivelesDominio = { "Básico", "Intermedio", "Avanzado" };
        public static readonly string[] NivelesRiesgo = { "Bajo", "Medio", "Alto" };
        public static readonly string[] TiposRecurso = { "PDF", "Video", "Guía", "Presentación", "Enlace" };
        public static readonly string[] TiposRepositorio = { "Local", "Nube", "Departamental" };
        public static readonly string[] NivelesAcceso = { "Total", "Limitado" };
        public static readonly string[] RolesRegistro = { Roles.Estudiante, Roles.Tutor };

        public static IReadOnlyList<string> Obtener(string nombre) => nombre switch
        {
            nameof(Areas) => Areas,
            nameof(Carreras) => Carreras,
            nameof(NivelesDominio) => NivelesDominio,
            nameof(NivelesRiesgo) => NivelesRiesgo,
            nameof(TiposRecurso) => TiposRecurso,
            nameof(TiposRepositorio) => TiposRepositorio,
            nameof(NivelesAcceso) => NivelesAcceso,
            nameof(RolesRegistro) => RolesRegistro,
            nameof(EstadosEmparejamiento) => EstadosEmparejamiento.Todos,
            _ => throw new ArgumentException($"Catálogo desconocido: {nombre}")
        };
    }

    public static class Roles
    {
        public const string Administrador = "Administrador";
        public const string Tutor = "Tutor";
        public const string Estudiante = "Estudiante";
    }

    public static class EstadosEmparejamiento
    {
        public const string Pendiente = "Pendiente";
        public const string Activo = "Activo";
        public const string Finalizado = "Finalizado";
        public const string Cancelado = "Cancelado";

        public static readonly string[] Todos = { Pendiente, Activo, Finalizado, Cancelado };
    }

    /// <summary>Límites y patrones usados por las validaciones.</summary>
    public static class Reglas
    {
        // Semestre: de 1 a la duración de la carrera; 12 es la carrera más larga (Medicina)
        public const int NivelMinimo = 1;
        public const int NivelMaximo = 12;
        public const double PromedioMinimo = 0;
        public const double PromedioMaximo = 100;

        public const int NombreMinimo = 2;
        public const int NombreMaximo = 50;
        public const int CorreoMaximo = 100;
        public const int PasswordMinimo = 6;
        public const int PasswordMaximo = 100;

        public const int MaxIntentosLogin = 5;
        public const int MinutosBloqueoLogin = 15;

        // Obliga a que exista un @ y un dominio con punto (ej. nombre@dominio.com)
        public const string PatronCorreo = @"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$";
        // Solo letras (con tildes y ñ), separadas por un espacio, guion o apóstrofo
        public const string PatronNombre = @"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+([ '\-][A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+)*$";
        public const string PatronMatricula = @"^\d{4}-\d{4}$";
        public const string PatronCodigoAsignatura = @"^[A-Za-z]{3}-\d{3}$";

        /// <summary>Mensaje de error si el semestre no existe en la carrera, o null si es correcto.</summary>
        public static string? ValidarSemestre(string? carrera, int semestre)
        {
            var duracion = Catalogos.DuracionCarrera(carrera);
            if (duracion == 0 || (semestre >= NivelMinimo && semestre <= duracion)) return null;
            return $"La carrera de {carrera} dura {duracion} semestres: el semestre debe estar entre {NivelMinimo} y {duracion}.";
        }

        public const string MsgCorreo = "El correo debe llevar @ y un dominio válido (ej.: nombre@dominio.com)";
        public const string MsgNombre = "Solo se permiten letras y espacios (sin números ni símbolos)";
        public const string MsgMatricula = "La matrícula debe tener el formato 0000-0000 (ej.: 2026-0001)";
    }
}
