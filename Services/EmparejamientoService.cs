using EcosistemaAcademico.Models;
using EcosistemaAcademico.Models.Data;
using EcosistemaAcademico.Models.Entidades;
using Microsoft.EntityFrameworkCore;

namespace EcosistemaAcademico.Services
{
    /// <summary>
    /// Algoritmo de emparejamiento estudiante-tutor.
    /// Puntaje de afinidad (0 a 100):
    ///   Dominio de la asignatura  30  (Avanzado 30, Intermedio 20, Básico 10)
    ///   Calificación del tutor    30  (calificación / 5 × 30)
    ///   Experiencia               20  (mín(años, 10) / 10 × 20)
    ///   Carga disponible          20  ((1 − vigentes / capacidad) × 20)
    /// </summary>
    public class EmparejamientoService
    {
        private readonly AppDbContext _context;
        public EmparejamientoService(AppDbContext context) { _context = context; }

        private static readonly string[] Vigentes =
            { EstadosEmparejamiento.Pendiente, EstadosEmparejamiento.Activo };

        public static double CalcularPuntaje(string nivelDominio, decimal calificacion,
                                             int aniosExperiencia, int vigentes, int capacidad)
        {
            double dominio = nivelDominio switch
            {
                "Avanzado" => 30,
                "Intermedio" => 20,
                _ => 10
            };
            double calif = (double)Math.Clamp(calificacion, 0m, 5m) / 5 * 30;
            double experiencia = Math.Min(Math.Max(aniosExperiencia, 0), 10) / 10.0 * 20;
            double carga = capacidad > 0 ? Math.Max(0, 1.0 - (double)vigentes / capacidad) * 20 : 0;
            return Math.Round(dominio + calif + experiencia + carga, 1);
        }

        /// <summary>Emparejamientos Pendiente o Activo de cada tutor.</summary>
        public Task<Dictionary<int, int>> CargasVigentesAsync(int? excluirEmparejamientoId = null) =>
            _context.Emparejamientos
                .Where(e => Vigentes.Contains(e.Estado) && e.Id != (excluirEmparejamientoId ?? 0))
                .GroupBy(e => e.TutorId)
                .Select(g => new { TutorId = g.Key, Total = g.Count() })
                .ToDictionaryAsync(x => x.TutorId, x => x.Total);

        /// <summary>
        /// Ranking de tutores para un estudiante y una asignatura. Solo entran tutores activos,
        /// con la asignatura asignada, con cupo, y que no hayan rechazado antes a este estudiante
        /// en esta asignatura.
        /// </summary>
        public async Task<List<CandidatoTutor>> CalcularCandidatosAsync(int estudianteId, int asignaturaId)
        {
            var relaciones = await _context.TutorAsignaturas
                .Include(x => x.Tutor)
                .Where(x => x.AsignaturaId == asignaturaId && x.Estado && x.Tutor!.Estado)
                .ToListAsync();

            var cargas = await CargasVigentesAsync();

            // Tutores que ya atienden (o rechazaron) a este estudiante en esta asignatura
            var excluidos = await _context.Emparejamientos
                .Where(e => e.EstudianteId == estudianteId && e.AsignaturaId == asignaturaId
                            && e.Estado != EstadosEmparejamiento.Finalizado)
                .Select(e => e.TutorId)
                .ToListAsync();

            var lista = new List<CandidatoTutor>();
            foreach (var r in relaciones)
            {
                var t = r.Tutor!;
                int vigentes = cargas.GetValueOrDefault(t.Id, 0);
                if (vigentes >= t.CapacidadMaxima) continue;  // sin cupo
                if (excluidos.Contains(t.Id)) continue;

                lista.Add(new CandidatoTutor
                {
                    TutorId = t.Id,
                    Nombre = t.Nombre + " " + t.Apellido,
                    Disponibilidad = t.Disponibilidad,
                    NivelDominio = r.NivelDominio,
                    AniosExperiencia = r.AniosExperiencia,
                    Calificacion = t.CalificacionPromedio,
                    CuposLibres = t.CapacidadMaxima - vigentes,
                    Puntaje = CalcularPuntaje(r.NivelDominio, t.CalificacionPromedio,
                                              r.AniosExperiencia, vigentes, t.CapacidadMaxima)
                });
            }

            // Desempate: más cupos libres y luego más calificación
            return lista
                .OrderByDescending(c => c.Puntaje)
                .ThenByDescending(c => c.CuposLibres)
                .ThenByDescending(c => c.Calificacion)
                .ToList();
        }

        /// <summary>
        /// Elige automáticamente al mejor tutor y crea el emparejamiento (estado Pendiente,
        /// a la espera de que el tutor lo acepte).
        /// </summary>
        public async Task<ResultadoAsignacion> AsignarAutomaticoAsync(int estudianteId, int asignaturaId)
        {
            var estudiante = await _context.Estudiantes.FindAsync(estudianteId);
            var asignatura = await _context.Asignaturas.FindAsync(asignaturaId);

            var resultado = new ResultadoAsignacion
            {
                Estudiante = estudiante == null ? "" : $"{estudiante.Nombre} {estudiante.Apellido}",
                Asignatura = asignatura?.Nombre ?? ""
            };

            if (estudiante == null || asignatura == null)
            {
                resultado.Mensaje = "El estudiante o la asignatura no existen.";
                return resultado;
            }
            if (!estudiante.Estado)
            {
                resultado.Mensaje = $"{resultado.Estudiante} está inactivo.";
                return resultado;
            }
            if (!asignatura.Estado)
            {
                resultado.Mensaje = $"La asignatura {asignatura.Nombre} está inactiva.";
                return resultado;
            }

            var vigente = await _context.Emparejamientos
                .Include(e => e.Tutor)
                .FirstOrDefaultAsync(e => e.EstudianteId == estudianteId && e.AsignaturaId == asignaturaId
                                          && Vigentes.Contains(e.Estado));
            if (vigente != null)
            {
                resultado.Mensaje = $"{resultado.Estudiante} ya tiene a {vigente.Tutor?.Nombre} {vigente.Tutor?.Apellido} " +
                                    $"como tutor de {asignatura.Nombre} ({vigente.Estado.ToLower()}).";
                return resultado;
            }

            resultado.Ranking = await CalcularCandidatosAsync(estudianteId, asignaturaId);
            var mejor = resultado.Ranking.FirstOrDefault();
            if (mejor == null)
            {
                resultado.Mensaje = $"No hay tutores disponibles para {asignatura.Nombre}: " +
                                    "ninguno tiene la asignatura asignada, está activo y tiene cupo.";
                return resultado;
            }

            var emp = new Emparejamiento
            {
                EstudianteId = estudianteId,
                TutorId = mejor.TutorId,
                AsignaturaId = asignaturaId,
                PuntajeAfinidad = mejor.Puntaje,
                Fecha = DateTime.Today,
                Estado = EstadosEmparejamiento.Pendiente
            };
            _context.Emparejamientos.Add(emp);
            await _context.SaveChangesAsync();

            resultado.Exito = true;
            resultado.Tutor = mejor.Nombre;
            resultado.Puntaje = mejor.Puntaje;
            resultado.EmparejamientoId = emp.Id;
            resultado.Mensaje = $"{resultado.Estudiante} fue emparejado con {mejor.Nombre} en " +
                                $"{asignatura.Nombre} (afinidad {mejor.Puntaje:0.0}).";
            return resultado;
        }

        /// <summary>
        /// Empareja a todos los estudiantes con diagnóstico de riesgo Alto o Medio que aún
        /// no tienen tutor vigente en esa asignatura. Primero los de riesgo Alto.
        /// </summary>
        public async Task<List<ResultadoAsignacion>> EmparejarEstudiantesEnRiesgoAsync()
        {
            var pendientes = await _context.Diagnosticos
                .Where(d => (d.NivelRiesgo == "Alto" || d.NivelRiesgo == "Medio") && d.Estudiante!.Estado)
                .Where(d => !_context.Emparejamientos.Any(e =>
                    e.EstudianteId == d.EstudianteId && e.AsignaturaId == d.AsignaturaId &&
                    Vigentes.Contains(e.Estado)))
                .Select(d => new
                {
                    d.EstudianteId,
                    d.AsignaturaId,
                    d.Fecha,
                    Prioridad = d.NivelRiesgo == "Alto" ? 0 : 1,
                    d.Estudiante!.Promedio
                })
                .ToListAsync();

            // Una tutoría finalizada después del diagnóstico ya lo atendió
            var finalizadas = await _context.Emparejamientos
                .Where(e => e.Estado == EstadosEmparejamiento.Finalizado)
                .Select(e => new
                {
                    e.EstudianteId,
                    e.AsignaturaId,
                    Fin = _context.Seguimientos.Where(s => s.EmparejamientoId == e.Id)
                              .Max(s => (DateTime?)s.Fecha) ?? e.Fecha
                })
                .ToListAsync();

            var ordenados = pendientes
                .Where(p => !finalizadas.Any(f => f.EstudianteId == p.EstudianteId &&
                                                  f.AsignaturaId == p.AsignaturaId && f.Fin >= p.Fecha))
                .GroupBy(p => new { p.EstudianteId, p.AsignaturaId })
                .Select(g => g.OrderBy(x => x.Prioridad).First())
                .OrderBy(p => p.Prioridad)
                .ThenBy(p => p.Promedio);

            var resultados = new List<ResultadoAsignacion>();
            foreach (var p in ordenados)
                resultados.Add(await AsignarAutomaticoAsync(p.EstudianteId, p.AsignaturaId));
            return resultados;
        }

        /// <summary>Puntaje de un tutor concreto para una asignatura (emparejamiento manual).</summary>
        public async Task<double> PuntajeDeTutorAsync(int tutorId, int asignaturaId, int? excluirEmparejamientoId)
        {
            var rel = await _context.TutorAsignaturas.Include(x => x.Tutor)
                .FirstOrDefaultAsync(x => x.TutorId == tutorId && x.AsignaturaId == asignaturaId);
            if (rel?.Tutor == null) return 0;

            var cargas = await CargasVigentesAsync(excluirEmparejamientoId);
            return CalcularPuntaje(rel.NivelDominio, rel.Tutor.CalificacionPromedio, rel.AniosExperiencia,
                                   cargas.GetValueOrDefault(tutorId, 0), rel.Tutor.CapacidadMaxima);
        }
    }
}
