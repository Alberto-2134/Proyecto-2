using EcosistemaAcademico.Models;
using EcosistemaAcademico.Models.Data;
using EcosistemaAcademico.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcosistemaAcademico.Controllers
{
    /// <summary>Acciones del tutor sobre los emparejamientos que le asignaron.</summary>
    [Authorize(Roles = Roles.Tutor)]
    public class TutoriasController : Controller
    {
        private readonly AppDbContext _context;
        private readonly EmparejamientoService _servicio;

        public TutoriasController(AppDbContext context, EmparejamientoService servicio)
        {
            _context = context;
            _servicio = servicio;
        }

        [HttpPost]
        public async Task<IActionResult> Aceptar(int id)
        {
            var tutorId = User.ObtenerId();
            var emp = await _context.Emparejamientos.Include(e => e.Estudiante)
                .FirstOrDefaultAsync(e => e.Id == id && e.TutorId == tutorId);
            if (emp == null) return NotFound();

            if (emp.Estado == EstadosEmparejamiento.Pendiente)
            {
                emp.Estado = EstadosEmparejamiento.Activo;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = $"Aceptaste la tutoría de {emp.Estudiante?.Nombre} {emp.Estudiante?.Apellido}.";
            }
            return RedirectToAction("Index", "Home");
        }

        // Al rechazar, el sistema busca automáticamente al siguiente mejor tutor
        [HttpPost]
        public async Task<IActionResult> Rechazar(int id)
        {
            var tutorId = User.ObtenerId();
            var emp = await _context.Emparejamientos.Include(e => e.Estudiante)
                .FirstOrDefaultAsync(e => e.Id == id && e.TutorId == tutorId);
            if (emp == null) return NotFound();

            if (emp.Estado == EstadosEmparejamiento.Pendiente)
            {
                emp.Estado = EstadosEmparejamiento.Cancelado;
                await _context.SaveChangesAsync();

                var r = await _servicio.AsignarAutomaticoAsync(emp.EstudianteId, emp.AsignaturaId);
                TempData["Mensaje"] = $"Rechazaste la tutoría de {emp.Estudiante?.Nombre} {emp.Estudiante?.Apellido}. " +
                    (r.Exito ? $"El sistema la reasignó a {r.Tutor}." : "No hay otro tutor disponible; el administrador lo revisará.");
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
