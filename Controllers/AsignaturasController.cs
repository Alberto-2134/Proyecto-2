using EcosistemaAcademico.Models;
using EcosistemaAcademico.Models.Data;
using EcosistemaAcademico.Models.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcosistemaAcademico.Controllers
{
    [Authorize(Roles = Roles.Administrador)]
    public class AsignaturasController : Controller
    {
        private readonly AppDbContext _context;
        public AsignaturasController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
            => View(await _context.Asignaturas.OrderBy(a => a.Codigo).ToListAsync());

        public async Task<IActionResult> Formulario(int? id)
        {
            var model = id == null ? new Asignatura() : await _context.Asignaturas.FindAsync(id);
            if (model == null) return NotFound();
            return PartialView("_Form", model);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(Asignatura model)
        {
            model.Codigo = (model.Codigo ?? "").Trim().ToUpperInvariant();

            if (await _context.Asignaturas.AnyAsync(a => a.Codigo == model.Codigo && a.Id != model.Id))
                ModelState.AddModelError(nameof(model.Codigo), "Ya existe una asignatura con ese código");

            // Si cambia de área, los tutores asignados dejarían de ser especialistas
            if (model.Id != 0)
            {
                var tutores = await _context.TutorAsignaturas
                    .Where(x => x.AsignaturaId == model.Id && x.Tutor!.Especialidad != model.Area)
                    .Select(x => x.Tutor!.Nombre + " " + x.Tutor.Apellido)
                    .ToListAsync();
                if (tutores.Any())
                    ModelState.AddModelError(nameof(model.Area),
                        $"La imparten tutores de otra especialidad ({string.Join(", ", tutores)}). " +
                        "Quita esas asignaciones antes de cambiar el área.");
            }

            if (!ModelState.IsValid) return PartialView("_Form", model);

            if (model.Id == 0) _context.Asignaturas.Add(model);
            else _context.Asignaturas.Update(model);

            await _context.SaveChangesAsync();
            TempData["Mensaje"] = $"Asignatura {model.Codigo} guardada.";
            return Json(new { ok = true });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var item = await _context.Asignaturas.FindAsync(id);
            if (item != null)
            {
                try
                {
                    _context.Asignaturas.Remove(item);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = "Asignatura eliminada.";
                }
                catch (DbUpdateException)
                {
                    TempData["Error"] = "No se puede eliminar: la asignatura está en uso. Puedes desactivarla en su lugar.";
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
