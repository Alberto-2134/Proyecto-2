using EcosistemaAcademico.Models;
using EcosistemaAcademico.Models.Data;
using EcosistemaAcademico.Models.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcosistemaAcademico.Controllers
{
    [Authorize(Roles = Roles.Administrador)]
    public class EstudiantesController : Controller
    {
        private readonly AppDbContext _context;
        public EstudiantesController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
            => View(await _context.Estudiantes.OrderBy(e => e.Apellido).ThenBy(e => e.Nombre).ToListAsync());

        public async Task<IActionResult> Formulario(int? id)
        {
            var model = id == null ? new Estudiante() : await _context.Estudiantes.FindAsync(id);
            if (model == null) return NotFound();
            return PartialView("_Form", model);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(Estudiante model, string? password)
        {
            // Estos campos los asigna el sistema, no el formulario
            ModelState.Remove(nameof(model.PasswordHash));
            ModelState.Remove(nameof(model.Rol));
            ModelState.Remove(nameof(model.NecesitaIntervencion));

            model.Correo = (model.Correo ?? "").Trim().ToLowerInvariant();

            if (model.Id == 0 && string.IsNullOrWhiteSpace(password))
                ModelState.AddModelError("password", "La contraseña es obligatoria al crear");
            if (!string.IsNullOrWhiteSpace(password) && password.Length < Reglas.PasswordMinimo)
                ModelState.AddModelError("password", $"La contraseña debe tener al menos {Reglas.PasswordMinimo} caracteres");

            if (await _context.Usuarios.AnyAsync(u => u.Correo == model.Correo && u.Id != model.Id))
                ModelState.AddModelError(nameof(model.Correo), "Ese correo ya está registrado");
            if (await _context.Estudiantes.AnyAsync(e => e.Matricula == model.Matricula && e.Id != model.Id))
                ModelState.AddModelError(nameof(model.Matricula), "Esa matrícula ya está registrada");

            if (Reglas.ValidarSemestre(model.Carrera, model.Nivel) is string errorSemestre)
                ModelState.AddModelError(nameof(model.Nivel), errorSemestre);

            if (!ModelState.IsValid) return PartialView("_Form", model);

            if (model.Id == 0)
            {
                model.Rol = Roles.Estudiante;
                model.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
                model.FechaRegistro = DateTime.Now;
                model.NecesitaIntervencion = false;
                _context.Estudiantes.Add(model);
            }
            else
            {
                var actual = await _context.Estudiantes.FindAsync(model.Id);
                if (actual == null) return NotFound();

                actual.Nombre = model.Nombre.Trim();
                actual.Apellido = model.Apellido.Trim();
                actual.Correo = model.Correo;
                actual.Estado = model.Estado;
                actual.Matricula = model.Matricula;
                actual.Carrera = model.Carrera;
                actual.Nivel = model.Nivel;
                actual.Promedio = model.Promedio;

                if (!string.IsNullOrWhiteSpace(password))
                    actual.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            }

            await _context.SaveChangesAsync();
            TempData["Mensaje"] = $"Estudiante {model.Nombre} {model.Apellido} guardado.";
            return Json(new { ok = true });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var item = await _context.Estudiantes.FindAsync(id);
            if (item != null)
            {
                try
                {
                    _context.Estudiantes.Remove(item);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = "Estudiante eliminado.";
                }
                catch (DbUpdateException)
                {
                    TempData["Error"] = "No se puede eliminar: el estudiante tiene diagnósticos o emparejamientos. Puedes desactivarlo en su lugar.";
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
