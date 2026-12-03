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
    // El administrador gestiona todos; el tutor solo los recursos de los que es autor
    [Authorize(Roles = Roles.Administrador + "," + Roles.Tutor)]
    public class RecursosController : Controller
    {
        private readonly AppDbContext _context;
        public RecursosController(AppDbContext context) { _context = context; }

        private bool EsTutor => User.IsInRole(Roles.Tutor);

        private IQueryable<RecursoAcademico> RecursosPermitidos()
        {
            var q = _context.Recursos.AsQueryable();
            if (EsTutor)
            {
                var id = User.ObtenerId();
                q = q.Where(r => r.TutorId == id);
            }
            return q;
        }

        private async Task CargarListas()
        {
            var asignaturasQ = _context.Asignaturas.Where(a => a.Estado);
            if (EsTutor)
            {
                // El tutor solo publica en las asignaturas que imparte
                var id = User.ObtenerId();
                asignaturasQ = asignaturasQ.Where(a => _context.TutorAsignaturas.Any(x => x.TutorId == id && x.AsignaturaId == a.Id));
            }
            var asignaturas = await asignaturasQ
                .OrderBy(a => a.Codigo)
                .Select(a => new { a.Id, Nombre = a.Codigo + " - " + a.Nombre })
                .ToListAsync();
            var repositorios = await _context.Repositorios
                .Where(r => r.Estado)
                .Select(r => new { r.Id, Nombre = r.Nombre + " (" + r.Sede + ")" })
                .ToListAsync();
            var tutores = await _context.Tutores
                .Where(t => t.Estado)
                .OrderBy(t => t.Apellido)
                .Select(t => new { t.Id, Nombre = t.Nombre + " " + t.Apellido + " (" + t.Especialidad + ")" })
                .ToListAsync();

            ViewBag.Asignaturas = new SelectList(asignaturas, "Id", "Nombre");
            ViewBag.Repositorios = new SelectList(repositorios, "Id", "Nombre");
            ViewBag.Tutores = new SelectList(tutores, "Id", "Nombre");
        }

        public async Task<IActionResult> Index()
            => View(await RecursosPermitidos()
                .Include(r => r.Asignatura)
                .Include(r => r.Repositorio)
                .Include(r => r.Tutor)
                .OrderByDescending(r => r.FechaSubida)
                .ToListAsync());

        public async Task<IActionResult> Formulario(int? id)
        {
            var model = id == null
                ? new RecursoAcademico()
                : await RecursosPermitidos().AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
            if (model == null) return NotFound();
            await CargarListas();
            return PartialView("_Form", model);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(RecursoAcademico model)
        {
            if (EsTutor)
            {
                if (model.Id != 0 && !await RecursosPermitidos().AnyAsync(r => r.Id == model.Id)) return NotFound();
                model.TutorId = User.ObtenerId();       // el autor siempre es el propio tutor
                ModelState.Remove(nameof(model.TutorId));
            }

            // El autor debe ser un tutor que imparte esa asignatura
            if (model.TutorId > 0 && model.AsignaturaId > 0 &&
                !await _context.TutorAsignaturas.AnyAsync(x => x.TutorId == model.TutorId && x.AsignaturaId == model.AsignaturaId))
                ModelState.AddModelError(nameof(model.AsignaturaId),
                    EsTutor ? "Solo puedes publicar recursos de las asignaturas que impartes"
                            : "El tutor autor no imparte esa asignatura (revisa Tutor-Asignatura)");

            if (!ModelState.IsValid)
            {
                await CargarListas();
                return PartialView("_Form", model);
            }

            if (model.Id == 0) _context.Recursos.Add(model);
            else _context.Recursos.Update(model);

            await _context.SaveChangesAsync();
            TempData["Mensaje"] = $"Recurso \"{model.Titulo}\" guardado.";
            return Json(new { ok = true });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var item = await RecursosPermitidos().FirstOrDefaultAsync(r => r.Id == id);
            if (item != null)
            {
                _context.Recursos.Remove(item);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Recurso eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
