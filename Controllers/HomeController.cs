using System.Diagnostics;
using EcosistemaAcademico.Models;
using EcosistemaAcademico.Models.Data;
using EcosistemaAcademico.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcosistemaAcademico.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context) { _context = context; }

        private static readonly string[] Vigentes =
            { EstadosEmparejamiento.Pendiente, EstadosEmparejamiento.Activo };

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole(Roles.Estudiante)) return await PanelEstudiante();
            if (User.IsInRole(Roles.Tutor)) return await PanelTutor();
            if (!User.IsInRole(Roles.Administrador)) return Forbid();

            var vm = new DashboardViewModel
            {
                TotalEstudiantes = await _context.Estudiantes.CountAsync(e => e.Estado),
                TotalTutores = await _context.Tutores.CountAsync(t => t.Estado),
                TotalRecursos = await _context.Recursos.CountAsync(r => r.Estado),
                EstudiantesEnRiesgo = await _context.Estudiantes.CountAsync(e => e.Estado && e.NecesitaIntervencion),
                EmparejamientosActivos = await _context.Emparejamientos.CountAsync(e => e.Estado == EstadosEmparejamiento.Activo),

                RiesgoBajo = await _context.Diagnosticos.CountAsync(d => d.NivelRiesgo == "Bajo"),
                RiesgoMedio = await _context.Diagnosticos.CountAsync(d => d.NivelRiesgo == "Medio"),
                RiesgoAlto = await _context.Diagnosticos.CountAsync(d => d.NivelRiesgo == "Alto"),

                EmpPendientes = await _context.Emparejamientos.CountAsync(e => e.Estado == EstadosEmparejamiento.Pendiente),
                EmpActivos = await _context.Emparejamientos.CountAsync(e => e.Estado == EstadosEmparejamiento.Activo),
                EmpFinalizados = await _context.Emparejamientos.CountAsync(e => e.Estado == EstadosEmparejamiento.Finalizado),
                EmpCancelados = await _context.Emparejamientos.CountAsync(e => e.Estado == EstadosEmparejamiento.Cancelado)
            };

            // Promedio de mejora (después - antes); 0 si aún no hay seguimientos
            vm.MejoraPromedio = await _context.Seguimientos
                .AverageAsync(s => (double?)(s.CalificacionDespues - s.CalificacionAntes)) ?? 0;

            // Estudiantes en riesgo que todavía no tienen un tutor vigente
            vm.EstudiantesSinTutor = await _context.Estudiantes
                .Where(e => e.Estado && e.NecesitaIntervencion &&
                            !_context.Emparejamientos.Any(m => m.EstudianteId == e.Id && Vigentes.Contains(m.Estado)))
                .OrderBy(e => e.Apellido)
                .Take(5)
                .ToListAsync();

            // Los 5 tutores con más carga
            vm.CargaTutores = await _context.Tutores
                .Where(t => t.Estado)
                .Select(t => new CargaTutor
                {
                    Nombre = t.Nombre + " " + t.Apellido,
                    Capacidad = t.CapacidadMaxima,
                    Activos = _context.Emparejamientos.Count(m => m.TutorId == t.Id && Vigentes.Contains(m.Estado))
                })
                .OrderByDescending(c => c.Activos)
                .Take(5)
                .ToListAsync();

            // Tutores que se registraron y esperan aprobación
            vm.TutoresPendientes = await _context.Tutores
                .Where(t => !t.Estado)
                .OrderBy(t => t.FechaRegistro)
                .ToListAsync();

            return View(vm);
        }

        private async Task<IActionResult> PanelEstudiante()
        {
            // El Id sale de la sesión: el estudiante solo puede ver lo suyo
            var id = User.ObtenerId();
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null) return Forbid();

            var emparejamientos = await _context.Emparejamientos
                .Include(e => e.Tutor)
                .Include(e => e.Asignatura)
                .Where(e => e.EstudianteId == id && e.Estado != EstadosEmparejamiento.Cancelado)
                .OrderByDescending(e => e.Fecha)
                .ToListAsync();

            var empIds = emparejamientos.Select(e => e.Id).ToList();
            var seguimientos = await _context.Seguimientos
                .Where(s => empIds.Contains(s.EmparejamientoId))
                .ToListAsync();

            var tutorias = emparejamientos.Select(e =>
            {
                var segs = seguimientos
                    .Where(s => s.EmparejamientoId == e.Id)
                    .OrderBy(s => s.Fecha).ThenBy(s => s.Id)
                    .ToList();

                return new TutoriaItem
                {
                    Tutor = $"{e.Tutor?.Nombre} {e.Tutor?.Apellido}",
                    Asignatura = e.Asignatura?.Nombre ?? "",
                    Disponibilidad = e.Tutor?.Disponibilidad ?? "",
                    Estado = e.Estado,
                    Progreso = segs.Count > 0 ? segs.Max(s => s.Progreso) : 0,
                    CalificacionInicial = segs.Count > 0 ? segs.First().CalificacionAntes : null,
                    CalificacionActual = segs.Count > 0 ? segs.Last().CalificacionDespues : null,
                    ProximaSesion = segs.LastOrDefault()?.ProximaSesion
                };
            }).ToList();

            var diagnosticos = await _context.Diagnosticos
                .Include(d => d.Asignatura)
                .Where(d => d.EstudianteId == id)
                .OrderByDescending(d => d.Fecha)
                .ToListAsync();

            // Recursos de las asignaturas donde tiene diagnóstico o tutor
            var asignaturaIds = diagnosticos.Select(d => d.AsignaturaId)
                .Concat(emparejamientos.Select(e => e.AsignaturaId))
                .Distinct()
                .ToList();

            var recursos = await _context.Recursos
                .Include(r => r.Asignatura)
                .Include(r => r.Repositorio)
                .Where(r => r.Estado && asignaturaIds.Contains(r.AsignaturaId))
                .OrderByDescending(r => r.FechaSubida)
                .Take(8)
                .ToListAsync();

            var hoy = DateTime.Today;
            var vm = new PanelEstudianteViewModel
            {
                NombreCompleto = $"{estudiante.Nombre} {estudiante.Apellido}",
                Carrera = estudiante.Carrera,
                Nivel = estudiante.Nivel,
                Promedio = estudiante.Promedio,
                Tutorias = tutorias,
                TutoriasVigentes = tutorias.Count(t => Vigentes.Contains(t.Estado)),
                ProximaSesion = tutorias
                    .Where(t => t.Estado != EstadosEmparejamiento.Finalizado && t.ProximaSesion >= hoy)
                    .OrderBy(t => t.ProximaSesion)
                    .Select(t => t.ProximaSesion)
                    .FirstOrDefault(),
                Diagnosticos = diagnosticos,
                Recursos = recursos
            };

            return View("PanelEstudiante", vm);
        }

        private async Task<IActionResult> PanelTutor()
        {
            var id = User.ObtenerId();
            var tutor = await _context.Tutores.FindAsync(id);
            if (tutor == null) return Forbid();

            var emparejamientos = await _context.Emparejamientos
                .Include(e => e.Estudiante)
                .Include(e => e.Asignatura)
                .Where(e => e.TutorId == id && e.Estado != EstadosEmparejamiento.Cancelado)
                .OrderByDescending(e => e.Fecha)
                .ToListAsync();

            var empIds = emparejamientos.Select(e => e.Id).ToList();
            var seguimientos = await _context.Seguimientos
                .Where(s => empIds.Contains(s.EmparejamientoId))
                .ToListAsync();

            var estudianteIds = emparejamientos.Select(e => e.EstudianteId).Distinct().ToList();
            var diagnosticos = await _context.Diagnosticos
                .Where(d => estudianteIds.Contains(d.EstudianteId))
                .OrderByDescending(d => d.Fecha)
                .ToListAsync();

            EstudianteTutorado Convertir(Models.Entidades.Emparejamiento e)
            {
                var segs = seguimientos.Where(s => s.EmparejamientoId == e.Id)
                    .OrderBy(s => s.Fecha).ThenBy(s => s.Id).ToList();
                var diag = diagnosticos.FirstOrDefault(d => d.EstudianteId == e.EstudianteId && d.AsignaturaId == e.AsignaturaId);
                return new EstudianteTutorado
                {
                    EmparejamientoId = e.Id,
                    Estado = e.Estado,
                    Estudiante = $"{e.Estudiante?.Nombre} {e.Estudiante?.Apellido}",
                    Matricula = e.Estudiante?.Matricula ?? "",
                    Carrera = e.Estudiante?.Carrera ?? "",
                    Correo = e.Estudiante?.Correo ?? "",
                    Asignatura = e.Asignatura?.Nombre ?? "",
                    NivelRiesgo = diag?.NivelRiesgo,
                    Debilidades = diag?.Debilidades,
                    Afinidad = e.PuntajeAfinidad,
                    Fecha = e.Fecha,
                    Progreso = segs.Count > 0 ? segs.Max(s => s.Progreso) : 0,
                    CalificacionInicial = segs.FirstOrDefault()?.CalificacionAntes,
                    CalificacionActual = segs.LastOrDefault()?.CalificacionDespues,
                    ProximaSesion = segs.LastOrDefault()?.ProximaSesion,
                    Sesiones = segs.Count
                };
            }

            var lista = emparejamientos.Select(Convertir).ToList();
            var hoy = DateTime.Today;

            var vm = new PanelTutorViewModel
            {
                NombreCompleto = $"{tutor.Nombre} {tutor.Apellido}",
                Especialidad = tutor.Especialidad,
                Disponibilidad = tutor.Disponibilidad,
                Calificacion = tutor.CalificacionPromedio,
                Capacidad = tutor.CapacidadMaxima,
                Pendientes = lista.Where(x => x.Estado == EstadosEmparejamiento.Pendiente).ToList(),
                Activos = lista.Where(x => x.Estado == EstadosEmparejamiento.Activo).ToList(),
                Finalizadas = lista.Where(x => x.Estado == EstadosEmparejamiento.Finalizado).ToList(),
                TotalRecursos = await _context.Recursos.CountAsync(r => r.TutorId == id),
                Asignaturas = await _context.TutorAsignaturas
                    .Where(x => x.TutorId == id && x.Estado)
                    .Select(x => x.Asignatura!.Codigo + " - " + x.Asignatura.Nombre + " (" + x.NivelDominio + ")")
                    .ToListAsync()
            };
            vm.Vigentes = vm.Pendientes.Count + vm.Activos.Count;
            vm.ProximaSesion = vm.Activos
                .Where(a => a.ProximaSesion >= hoy)
                .OrderBy(a => a.ProximaSesion)
                .Select(a => a.ProximaSesion)
                .FirstOrDefault();

            return View("PanelTutor", vm);
        }

        [AllowAnonymous]
        public IActionResult Privacy() => View();

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
            => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

        // Páginas de error por código (404, 400...)
        [AllowAnonymous]
        public IActionResult Estado(int codigo)
        {
            ViewBag.Codigo = codigo;
            return View();
        }
    }
}
