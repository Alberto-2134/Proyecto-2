using EcosistemaAcademico.Models;
using EcosistemaAcademico.Models.Data;
using EcosistemaAcademico.Models.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EcosistemaAcademico.Controllers
{
    [Authorize(Roles = Roles.Administrador)]
    public class TutorAsignaturasController : Controller
    {
        private readonly AppDbContext _context;
        public TutorAsignaturasController(AppDbContext context) { _context = context; }

        private async Task CargarListas()
        {
            var tutores = await _context.Tutores
                .OrderBy(t => t.Apellido)
                .Select(t => new { t.Id, Nombre = t.Nombre + " " + t.Apellido + " (" + t.Especialidad + ")", t.Especialidad })
                .ToListAsync();
            var asignaturas = await _context.Asignaturas
                .OrderBy(a => a.Codigo)
                .Select(a => new { a.Id, Nombre = a.Codigo + " - " + a.Nombre + " (" + a.Area + ")", a.Area })
                .ToListAsync();

            ViewBag.Tutores = new SelectList(tutores, "Id", "Nombre");
            ViewBag.Asignaturas = new SelectList(asignaturas, "Id", "Nombre");
            // Para filtrar en el formulario las asignaturas del área del tutor
            ViewBag.AreaTutor = tutores.ToDictionary(t => t.Id, t => t.Especialidad);
            ViewBag.AreaAsignatura = asignaturas.ToDictionary(a => a.Id, a => a.Area);
        }

        public async Task<IActionResult> Index()
            => View(await _context.TutorAsignaturas
                .Include(x => x.Tutor)
                .Include(x => x.Asignatura)
                .OrderBy(x => x.Tutor!.Apellido)
                .ToListAsync());

        public async Task<IActionResult> Formulario(int? id)
        {
            var model = id == null ? new TutorAsignatura() : await _context.TutorAsignaturas.FindAsync(id);
            if (model == null) return NotFound();
            await CargarListas();
            return PartialView("_Form", model);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(TutorAsignatura model)
        {
            var tutor = await _context.Tutores.FindAsync(model.TutorId);
            var asignatura = await _context.Asignaturas.FindAsync(model.AsignaturaId);

            // Solo los profesionales del área pueden impartir la asignatura
            if (tutor != null && asignatura != null && tutor.Especialidad != asignatura.Area)
                ModelState.AddModelError(nameof(model.AsignaturaId),
                    $"{tutor.Nombre} {tutor.Apellido} es especialista en {tutor.Especialidad}; " +
                    $"{asignatura.Nombre} pertenece al área de {asignatura.Area}. " +
                    "Solo puede impartir asignaturas de su área.");

            if (await _context.TutorAsignaturas.AnyAsync(x =>
                    x.TutorId == model.TutorId && x.AsignaturaId == model.AsignaturaId && x.Id != model.Id))
                ModelState.AddModelError("", "Ese tutor ya tiene asignada esa asignatura");

            if (!ModelState.IsValid)
            {
                await CargarListas();
                return PartialView("_Form", model);
            }

            if (model.Id == 0) _context.TutorAsignaturas.Add(model);
            else _context.TutorAsignaturas.Update(model);

            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "Asignación guardada.";
            return Json(new { ok = true });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var item = await _context.TutorAsignaturas.FindAsync(id);
            if (item != null)
            {
                _context.TutorAsignaturas.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Asignación eliminada.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
