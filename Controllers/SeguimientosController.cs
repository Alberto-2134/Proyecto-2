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
    // El administrador ve todo; el tutor solo los seguimientos de sus propios estudiantes
    [Authorize(Roles = Roles.Administrador + "," + Roles.Tutor)]
    public class SeguimientosController : Controller
    {
        private readonly AppDbContext _context;
        public SeguimientosController(AppDbContext context) { _context = context; }

        private bool EsTutor => User.IsInRole(Roles.Tutor);

        private IQueryable<Emparejamiento> EmparejamientosPermitidos()
        {
            var q = _context.Emparejamientos.AsQueryable();
            if (EsTutor)
            {
                var id = User.ObtenerId();
                q = q.Where(e => e.TutorId == id);
            }
            return q;
        }

        private async Task CargarListas(int? seleccionado = null)
        {
            var q = EmparejamientosPermitidos()
                .Include(e => e.Estudiante)
                .Include(e => e.Tutor)
                .Include(e => e.Asignatura)
                .Where(e => e.Estado == EstadosEmparejamiento.Activo ||
                            e.Estado == EstadosEmparejamiento.Finalizado ||
                            (!EsTutor && e.Estado == EstadosEmparejamiento.Pendiente) ||
                            e.Id == seleccionado);

            var emparejamientos = (await q.ToListAsync())
                .Select(e => new
                {
                    e.Id,
                    Nombre = $"{e.Estudiante?.Nombre} {e.Estudiante?.Apellido} | Tutor: {e.Tutor?.Nombre} {e.Tutor?.Apellido} | {e.Asignatura?.Codigo} ({e.Estado})"
                });

            ViewBag.Emparejamientos = new SelectList(emparejamientos, "Id", "Nombre");
        }

        // Actualiza el estado del emparejamiento según su mayor progreso
        private async Task ActualizarEstadoEmparejamiento(int emparejamientoId)
        {
            var emp = await _context.Emparejamientos.FindAsync(emparejamientoId);
            if (emp == null || emp.Estado == EstadosEmparejamiento.Cancelado) return;

            var seguimientos = _context.Seguimientos.Where(s => s.EmparejamientoId == emparejamientoId);
            if (!await seguimientos.AnyAsync()) return;

            var maxProgreso = await seguimientos.MaxAsync(s => s.Progreso);
            emp.Estado = maxProgreso >= 100 ? EstadosEmparejamiento.Finalizado : EstadosEmparejamiento.Activo;
            await _context.SaveChangesAsync();
        }

        public async Task<IActionResult> Index()
        {
            var permitidos = EmparejamientosPermitidos().Select(e => e.Id);
            return View(await _context.Seguimientos
                .Where(s => permitidos.Contains(s.EmparejamientoId))
                .Include(s => s.Emparejamiento).ThenInclude(e => e!.Estudiante)
                .Include(s => s.Emparejamiento).ThenInclude(e => e!.Tutor)
                .Include(s => s.Emparejamiento).ThenInclude(e => e!.Asignatura)
                .OrderByDescending(s => s.Fecha)
                .ThenByDescending(s => s.Id)
                .ToListAsync());
        }

        private async Task<SeguimientoAcademico?> BuscarPermitido(int id)
        {
            var permitidos = EmparejamientosPermitidos().Select(e => e.Id);
            return await _context.Seguimientos.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id && permitidos.Contains(s.EmparejamientoId));
        }

        public async Task<IActionResult> Formulario(int? id, int? emparejamientoId)
        {
            SeguimientoAcademico? model;
            if (id == null)
            {
                model = new SeguimientoAcademico();
                // Al abrirlo desde el panel del tutor, se precarga su emparejamiento y la última nota
                if (emparejamientoId != null && await EmparejamientosPermitidos().AnyAsync(e => e.Id == emparejamientoId))
                {
                    model.EmparejamientoId = emparejamientoId.Value;
                    var ultimo = await _context.Seguimientos
                        .Where(s => s.EmparejamientoId == emparejamientoId)
                        .OrderByDescending(s => s.Fecha).ThenByDescending(s => s.Id)
                        .FirstOrDefaultAsync();
                    if (ultimo != null)
                    {
                        model.CalificacionAntes = ultimo.CalificacionDespues;
                        model.Progreso = ultimo.Progreso;
                    }
                }
            }
            else
            {
                model = await BuscarPermitido(id.Value);
            }
            if (model == null) return NotFound();
            await CargarListas(model.EmparejamientoId);
            return PartialView("_Form", model);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(SeguimientoAcademico model)
        {
            // El tutor solo puede tocar seguimientos de sus emparejamientos
            if (model.Id != 0 && await BuscarPermitido(model.Id) == null) return NotFound();

            var emp = await EmparejamientosPermitidos().FirstOrDefaultAsync(e => e.Id == model.EmparejamientoId);
            if (model.EmparejamientoId > 0 && emp == null)
                ModelState.AddModelError(nameof(model.EmparejamientoId), "Emparejamiento no válido");
            else if (emp != null && emp.Estado == EstadosEmparejamiento.Cancelado)
                ModelState.AddModelError(nameof(model.EmparejamientoId), "No se puede registrar seguimiento de un emparejamiento cancelado");
            else if (EsTutor && emp != null && emp.Estado == EstadosEmparejamiento.Pendiente)
                ModelState.AddModelError(nameof(model.EmparejamientoId), "Primero acepta el emparejamiento desde tu panel");

            if (model.ProximaSesion != null && model.ProximaSesion < model.Fecha)
                ModelState.AddModelError(nameof(model.ProximaSesion), "La próxima sesión no puede ser antes de la fecha del seguimiento");

            if (!ModelState.IsValid)
            {
                await CargarListas(model.EmparejamientoId);
                return PartialView("_Form", model);
            }

            if (model.Id == 0) _context.Seguimientos.Add(model);
            else _context.Seguimientos.Update(model);

            await _context.SaveChangesAsync();
            await ActualizarEstadoEmparejamiento(model.EmparejamientoId);
            TempData["Mensaje"] = model.Progreso >= 100
                ? "Seguimiento guardado. La tutoría llegó al 100 % y quedó finalizada."
                : "Seguimiento guardado.";
            return Json(new { ok = true });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var permitido = await BuscarPermitido(id);
            if (permitido != null)
            {
                var item = await _context.Seguimientos.FindAsync(id);
                _context.Seguimientos.Remove(item!);
                await _context.SaveChangesAsync();
                await ActualizarEstadoEmparejamiento(permitido.EmparejamientoId);
                TempData["Mensaje"] = "Seguimiento eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
