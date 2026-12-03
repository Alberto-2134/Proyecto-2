using EcosistemaAcademico.Models;
using EcosistemaAcademico.Models.Data;
using EcosistemaAcademico.Models.Entidades;
using EcosistemaAcademico.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcosistemaAcademico.Controllers
{
    [Authorize(Roles = Roles.Administrador)]
    public class AdministradoresController : Controller
    {
        private readonly AppDbContext _context;
        public AdministradoresController(AppDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
            => View(await _context.Administradores.OrderBy(t => t.Apellido).ToListAsync());

        public async Task<IActionResult> Formulario(int? id)
        {
            var model = id == null ? new Administrador() : await _context.Administradores.FindAsync(id);
            if (model == null) return NotFound();
            return PartialView("_Form", model);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar(Administrador model, string? password)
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

            if (model.Id == User.ObtenerId() && !model.Estado)
                ModelState.AddModelError(nameof(model.Estado), "No puedes desactivar tu propia cuenta");

            if (!ModelState.IsValid) return PartialView("_Form", model);

            if (model.Id == 0)
            {
                model.Rol = Roles.Administrador;
                model.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
                model.FechaRegistro = DateTime.Now;
                _context.Administradores.Add(model);
            }
            else
            {
                var actual = await _context.Administradores.FindAsync(model.Id);
                if (actual == null) return NotFound();

                actual.Nombre = model.Nombre.Trim();
                actual.Apellido = model.Apellido.Trim();
                actual.Correo = model.Correo;
                actual.Estado = model.Estado;
                actual.Departamento = model.Departamento.Trim();
                actual.NivelAcceso = model.NivelAcceso;
                actual.Cargo = model.Cargo.Trim();

                if (!string.IsNullOrWhiteSpace(password))
                    actual.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            }

            await _context.SaveChangesAsync();
            TempData["Mensaje"] = $"Administrador {model.Nombre} {model.Apellido} guardado.";
            return Json(new { ok = true });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (id == User.ObtenerId())
            {
                TempData["Error"] = "No puedes eliminar tu propio usuario.";
                return RedirectToAction(nameof(Index));
            }

            var item = await _context.Administradores.FindAsync(id);
            if (item != null)
            {
                try
                {
                    _context.Administradores.Remove(item);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = "Administrador eliminado.";
                }
                catch (DbUpdateException)
                {
                    TempData["Error"] = "No se puede eliminar: tiene repositorios asignados.";
                }
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
