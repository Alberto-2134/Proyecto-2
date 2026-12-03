using EcosistemaAcademico.Models;
using EcosistemaAcademico.Models.Data;
using EcosistemaAcademico.Models.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcosistemaAcademico.Controllers
{
    [Authorize(Roles = Roles.Administrador)]
    public class TutoresController : Controller
    {
        private readonly AppDbContext _context;
        public TutoresController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            ViewBag.Cargas = await _context.Emparejamientos
                .Where(e => e.Estado == EstadosEmparejamiento.Pendiente || e.Estado == EstadosEmparejamiento.Activo)
                .GroupBy(e => e.TutorId)
                .ToDictionaryAsync(g => g.Key, g => g.Count());
            return View(await _context.Tutores.OrderBy(t => t.Estado).ThenBy(t => t.Apellido).ToListAsync());
        }

        public async Task<IActionResult> Formulario(int? id)
        {
            var model = id == null ? new Tutor() : await _context.Tutores.FindAsync(id);
            if (model == null) return NotFound();
            return PartialView("_Form", model);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(Tutor model, string? password)
        {
            ModelState.Remove(nameof(model.PasswordHash));
            ModelState.Remove(nameof(model.Rol));

            model.Correo = (model.Correo ?? "").Trim().ToLowerInvariant();

            if (model.Id == 0 && string.IsNullOrWhiteSpace(password))
                ModelState.AddModelError("password", "La contraseña es obligatoria al crear");
            if (!string.IsNullOrWhiteSpace(password) && password.Length < Reglas.PasswordMinimo)
                ModelState.AddModelError("password", $"La contraseña debe tener al menos {Reglas.PasswordMinimo} caracteres");

            if (await _context.Usuarios.AnyAsync(u => u.Correo == model.Correo && u.Id != model.Id))
                ModelState.AddModelError(nameof(model.Correo), "Ese correo ya está registrado");

            // Si cambia de especialidad, no puede quedarse con asignaturas de otra área
            if (model.Id != 0)
            {
                var fueraDeArea = await _context.TutorAsignaturas
                    .Where(x => x.TutorId == model.Id && x.Asignatura!.Area != model.Especialidad)
                    .Select(x => x.Asignatura!.Nombre)
                    .ToListAsync();
                if (fueraDeArea.Any())
                    ModelState.AddModelError(nameof(model.Especialidad),
                        $"El tutor imparte asignaturas de otra área ({string.Join(", ", fueraDeArea)}). " +
                        "Quítalas en Tutor-Asignatura antes de cambiar la especialidad.");
            }

            if (!ModelState.IsValid) return PartialView("_Form", model);

            if (model.Id == 0)
            {
                model.Rol = Roles.Tutor;
                model.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
                model.FechaRegistro = DateTime.Now;
                _context.Tutores.Add(model);
            }
            else
            {
                var actual = await _context.Tutores.FindAsync(model.Id);
                if (actual == null) return NotFound();

                actual.Nombre = model.Nombre.Trim();
                actual.Apellido = model.Apellido.Trim();
                actual.Correo = model.Correo;
                actual.Estado = model.Estado;
                actual.Especialidad = model.Especialidad;
                actual.Disponibilidad = model.Disponibilidad.Trim();
                actual.CalificacionPromedio = model.CalificacionPromedio;
                actual.CapacidadMaxima = model.CapacidadMaxima;

                if (!string.IsNullOrWhiteSpace(password))
                    actual.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            }

            await _context.SaveChangesAsync();
            TempData["Mensaje"] = $"Tutor {model.Nombre} {model.Apellido} guardado.";
            return Json(new { ok = true });
        }

        // Activa la cuenta de un tutor que se registró por su cuenta
        [HttpPost]
        public async Task<IActionResult> Aprobar(int id, string? volver)
        {
            var tutor = await _context.Tutores.FindAsync(id);
            if (tutor != null)
            {
                tutor.Estado = true;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = $"Se aprobó la cuenta de {tutor.Nombre} {tutor.Apellido}. " +
                                      "Recuerda asignarle sus asignaturas en Tutor-Asignatura.";
            }
            return volver == "inicio" ? RedirectToAction("Index", "Home") : RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var item = await _context.Tutores.FindAsync(id);
            if (item != null)
            {
                try
                {
                    _context.Tutores.Remove(item);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = "Tutor eliminado.";
                }
                catch (DbUpdateException)
                {
                    TempData["Error"] = "No se puede eliminar: el tutor tiene asignaturas, emparejamientos o recursos. Puedes desactivarlo en su lugar.";
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
