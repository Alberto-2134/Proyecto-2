using System.Security.Claims;
using EcosistemaAcademico.Models;
using EcosistemaAcademico.Models.Data;
using EcosistemaAcademico.Models.Entidades;
using EcosistemaAcademico.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcosistemaAcademico.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ControlIntentosLogin _intentos;

        public AccountController(AppDbContext context, ControlIntentosLogin intentos)
        {
            _context = context;
            _intentos = intentos;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new LoginViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var correo = model.Correo.Trim().ToLowerInvariant();

            // 1. ¿Está bloqueado por demasiados intentos?
            var espera = _intentos.TiempoBloqueoRestante(correo);
            if (espera != null)
            {
                ModelState.AddModelError("", MensajeBloqueo(espera.Value));
                return View(model);
            }

            // 2. Verificar credenciales
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Correo == correo);
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(model.Password, usuario.PasswordHash))
            {
                var restantes = _intentos.RegistrarFallo(correo);
                if (restantes == 0)
                    ModelState.AddModelError("", MensajeBloqueo(TimeSpan.FromMinutes(Reglas.MinutosBloqueoLogin)));
                else
                    ModelState.AddModelError("", $"Correo o contraseña incorrectos. Te quedan {restantes} " +
                                                 (restantes == 1 ? "intento." : "intentos."));
                return View(model);
            }

            _intentos.Reiniciar(correo);

            // 3. Solo con la contraseña correcta se revela el estado de la cuenta
            if (!usuario.Estado)
            {
                ModelState.AddModelError("", usuario.Rol == Roles.Tutor
                    ? "Tu cuenta de tutor está pendiente de aprobación por un administrador."
                    : "Tu cuenta está inactiva. Contacta a un administrador.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nombre + " " + usuario.Apellido),
                new Claim(ClaimTypes.Email, usuario.Correo),
                new Claim(ClaimTypes.Role, usuario.Rol)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            return RedirectToAction("Index", "Home");
        }

        private static string MensajeBloqueo(TimeSpan espera) =>
            $"Has superado el máximo de {Reglas.MaxIntentosLogin} intentos de inicio de sesión. " +
            $"Por seguridad, intenta de nuevo en {ControlIntentosLogin.TextoEspera(espera)}.";

        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            model.Correo = (model.Correo ?? "").Trim().ToLowerInvariant();
            model.Nombre = (model.Nombre ?? "").Trim();
            model.Apellido = (model.Apellido ?? "").Trim();

            if (model.Rol == Roles.Estudiante)
            {
                if (string.IsNullOrWhiteSpace(model.Matricula))
                    ModelState.AddModelError(nameof(model.Matricula), "La matrícula es obligatoria");
                else if (await _context.Estudiantes.AnyAsync(e => e.Matricula == model.Matricula))
                    ModelState.AddModelError(nameof(model.Matricula), "Esa matrícula ya está registrada");

                if (string.IsNullOrWhiteSpace(model.Carrera))
                    ModelState.AddModelError(nameof(model.Carrera), "La carrera es obligatoria");
                else if (Reglas.ValidarSemestre(model.Carrera, model.Nivel) is string errorSemestre)
                    ModelState.AddModelError(nameof(model.Nivel), errorSemestre);
            }
            else if (model.Rol == Roles.Tutor)
            {
                if (string.IsNullOrWhiteSpace(model.Especialidad))
                    ModelState.AddModelError(nameof(model.Especialidad), "La especialidad es obligatoria");
                if (string.IsNullOrWhiteSpace(model.Disponibilidad))
                    ModelState.AddModelError(nameof(model.Disponibilidad), "La disponibilidad es obligatoria");
            }

            if (await _context.Usuarios.AnyAsync(u => u.Correo == model.Correo))
                ModelState.AddModelError(nameof(model.Correo), "Ese correo ya está registrado");

            if (!ModelState.IsValid) return View(model);

            var hash = BCrypt.Net.BCrypt.HashPassword(model.Password);

            if (model.Rol == Roles.Estudiante)
            {
                _context.Estudiantes.Add(new Estudiante
                {
                    Nombre = model.Nombre,
                    Apellido = model.Apellido,
                    Correo = model.Correo,
                    PasswordHash = hash,
                    Rol = Roles.Estudiante,
                    FechaRegistro = DateTime.Now,
                    Estado = true,
                    Matricula = model.Matricula!.Trim(),
                    Carrera = model.Carrera!,
                    Nivel = model.Nivel,
                    Promedio = 0,
                    NecesitaIntervencion = false
                });
            }
            else
            {
                _context.Tutores.Add(new Tutor
                {
                    Nombre = model.Nombre,
                    Apellido = model.Apellido,
                    Correo = model.Correo,
                    PasswordHash = hash,
                    Rol = Roles.Tutor,
                    FechaRegistro = DateTime.Now,
                    Estado = false,                 // pendiente de aprobación
                    Especialidad = model.Especialidad!,
                    Disponibilidad = model.Disponibilidad!.Trim(),
                    CalificacionPromedio = 0,
                    CapacidadMaxima = 3
                });
            }

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = model.Rol == Roles.Tutor
                ? "Cuenta creada. Un administrador debe aprobarla antes de que puedas entrar."
                : "Cuenta creada. Ya puedes iniciar sesión.";
            return RedirectToAction(nameof(Login));
        }

        [Authorize, HttpGet]
        public IActionResult CambiarPassword() => View(new CambiarPasswordViewModel());

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarPassword(CambiarPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var usuario = await _context.Usuarios.FindAsync(User.ObtenerId());
            if (usuario == null) return RedirectToAction(nameof(Login));

            if (!BCrypt.Net.BCrypt.Verify(model.Actual, usuario.PasswordHash))
            {
                ModelState.AddModelError(nameof(model.Actual), "La contraseña actual no es correcta");
                return View(model);
            }
            if (model.Actual == model.Nueva)
            {
                ModelState.AddModelError(nameof(model.Nueva), "La nueva contraseña debe ser distinta de la actual");
                return View(model);
            }

            usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Nueva);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "Tu contraseña se cambió correctamente.";
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccesoDenegado() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }
    }
}
