using EcosistemaAcademico.Models;
using EcosistemaAcademico.Models.Data;
using EcosistemaAcademico.Models.Entidades;
using EcosistemaAcademico.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcosistemaAcademico.Controllers
{
    [Authorize(Roles = Roles.Administrador)]
    public class EmparejamientosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly EmparejamientoService _servicio;

        public EmparejamientosController(AppDbContext context, EmparejamientoService servicio)
        {
            _context = context;
            _servicio = servicio;
        }

        private static readonly string[] Vigentes =
            { EstadosEmparejamiento.Pendiente, EstadosEmparejamiento.Activo };

        private async Task CargarListas()
        {
            var estudiantes = await _context.Estudiantes
                .Where(e => e.Estado)
                .OrderBy(e => e.Apellido)
                .Select(e => new { e.Id, Nombre = e.Matricula + " - " + e.Nombre + " " + e.Apellido })
                .ToListAsync();
            var tutores = await _context.Tutores
                .Where(t => t.Estado)
                .OrderBy(t => t.Apellido)
                .Select(t => new { t.Id, Nombre = t.Nombre + " " + t.Apellido + " (" + t.Especialidad + ")" })
                .ToListAsync();
            var asignaturas = await _context.Asignaturas
                .Where(a => a.Estado)
                .OrderBy(a => a.Codigo)
                .Select(a => new { a.Id, Nombre = a.Codigo + " - " + a.Nombre })
                .ToListAsync();

            ViewBag.Estudiantes = new SelectList(estudiantes, "Id", "Nombre");
            ViewBag.Tutores = new SelectList(tutores, "Id", "Nombre");
            ViewBag.Asignaturas = new SelectList(asignaturas, "Id", "Nombre");
        }

        public async Task<IActionResult> Index()
        {
            await CargarListas();
            return View(await _context.Emparejamientos
                .Include(e => e.Estudiante)
                .Include(e => e.Tutor)
                .Include(e => e.Asignatura)
                .OrderByDescending(e => e.Fecha)
                .ThenByDescending(e => e.Id)
                .ToListAsync());
        }

        public async Task<IActionResult> Formulario(int? id)
        {
            var model = id == null ? new Emparejamiento() : await _context.Emparejamientos.FindAsync(id);
            if (model == null) return NotFound();
            await CargarListas();
            return PartialView("_Form", model);
        }

        // Emparejamiento manual: el administrador elige al tutor, el puntaje lo calcula el sistema
        [HttpPost]
        public async Task<IActionResult> Guardar(Emparejamiento model)
        {
            // Regla del grafo: solo existe la arista si el tutor imparte esa asignatura
            bool imparte = await _context.TutorAsignaturas.AnyAsync(x =>
                x.TutorId == model.TutorId && x.AsignaturaId == model.AsignaturaId && x.Estado);
            if (model.TutorId > 0 && model.AsignaturaId > 0 && !imparte)
                ModelState.AddModelError(nameof(model.TutorId),
                    "Ese tutor no tiene asignada esa asignatura (revisa Tutor-Asignatura)");

            bool vigente = Vigentes.Contains(model.Estado);
            if (vigente)
            {
                // Un estudiante solo puede tener un tutor vigente por asignatura
                bool duplicado = await _context.Emparejamientos.AnyAsync(x =>
                    x.EstudianteId == model.EstudianteId &&
                    x.AsignaturaId == model.AsignaturaId &&
                    Vigentes.Contains(x.Estado) &&
                    x.Id != model.Id);
                if (duplicado)
                    ModelState.AddModelError("", "El estudiante ya tiene un tutor vigente en esa asignatura");

                // El tutor debe tener cupo
                var tutor = await _context.Tutores.FindAsync(model.TutorId);
                if (tutor != null)
                {
                    int carga = await _context.Emparejamientos.CountAsync(x =>
                        x.TutorId == model.TutorId && Vigentes.Contains(x.Estado) && x.Id != model.Id);
                    if (carga >= tutor.CapacidadMaxima)
                        ModelState.AddModelError(nameof(model.TutorId),
                            $"{tutor.Nombre} {tutor.Apellido} no tiene cupo ({carga} de {tutor.CapacidadMaxima} estudiantes)");
                    if (!tutor.Estado)
                        ModelState.AddModelError(nameof(model.TutorId), "El tutor está inactivo");
                }
            }

            if (!ModelState.IsValid)
            {
                await CargarListas();
                return PartialView("_Form", model);
            }

            // El puntaje se recalcula solo si es nuevo o cambió el tutor o la asignatura
            var original = model.Id == 0 ? null
                : await _context.Emparejamientos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == model.Id);
            if (model.Id != 0 && original == null) return NotFound();
            model.PuntajeAfinidad = original != null && original.TutorId == model.TutorId &&
                                    original.AsignaturaId == model.AsignaturaId
                ? original.PuntajeAfinidad
                : await _servicio.PuntajeDeTutorAsync(model.TutorId, model.AsignaturaId,
                                                      model.Id == 0 ? null : model.Id);

            if (model.Id == 0) _context.Emparejamientos.Add(model);
            else _context.Emparejamientos.Update(model);

            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "Emparejamiento guardado.";
            return Json(new { ok = true });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var item = await _context.Emparejamientos.FindAsync(id);
            if (item != null)
            {
                try
                {
                    _context.Emparejamientos.Remove(item);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = "Emparejamiento eliminado.";
                }
                catch (DbUpdateException)
                {
                    TempData["Error"] = "No se puede eliminar: tiene seguimientos académicos registrados. Puedes cancelarlo en su lugar.";
                }
            }
            return RedirectToAction(nameof(Index));
        }

        // Muestra el ranking de tutores (vista previa, no asigna)
        public async Task<IActionResult> Sugerencias(int estudianteId, int asignaturaId)
        {
            var candidatos = await _servicio.CalcularCandidatosAsync(estudianteId, asignaturaId);
            return PartialView("_Sugerencias", candidatos);
        }

        // El sistema elige y asigna automáticamente al tutor con mayor afinidad
        [HttpPost]
        public async Task<IActionResult> AsignarAutomatico(int estudianteId, int asignaturaId)
        {
            if (estudianteId <= 0 || asignaturaId <= 0)
                return Json(new { ok = false, mensaje = "Selecciona un estudiante y una asignatura." });

            var r = await _servicio.AsignarAutomaticoAsync(estudianteId, asignaturaId);
            if (r.Exito) TempData["Mensaje"] = r.Mensaje;
            return Json(new { ok = r.Exito, mensaje = r.Mensaje });
        }

        // Empareja de una vez a todos los estudiantes en riesgo que no tienen tutor
        [HttpPost]
        public async Task<IActionResult> EmparejarEnRiesgo(string? volver)
        {
            var resultados = await _servicio.EmparejarEstudiantesEnRiesgoAsync();
            var asignados = resultados.Where(r => r.Exito).ToList();
            var fallidos = resultados.Where(r => !r.Exito).ToList();

            if (!resultados.Any())
                TempData["Mensaje"] = "Todos los estudiantes en riesgo ya tienen tutor. No hubo nada que asignar.";
            else
            {
                if (asignados.Any())
                    TempData["Mensaje"] = $"Se asignaron {asignados.Count} tutor(es) automáticamente: " +
                        string.Join("; ", asignados.Select(r => $"{r.Estudiante} → {r.Tutor} ({r.Asignatura}, {r.Puntaje:0.0})"));
                if (fallidos.Any())
                    TempData["Error"] = $"{fallidos.Count} sin tutor disponible: " +
                        string.Join("; ", fallidos.Select(r => r.Mensaje));
            }
            return volver == "inicio" ? RedirectToAction("Index", "Home") : RedirectToAction(nameof(Index));
        }
    }
}
