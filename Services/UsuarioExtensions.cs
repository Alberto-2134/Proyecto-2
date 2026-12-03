using System.Security.Claims;

namespace EcosistemaAcademico.Services
{
    public static class UsuarioExtensions
    {
        /// <summary>Id del usuario autenticado (sale de la cookie, no del formulario).</summary>
        public static int ObtenerId(this ClaimsPrincipal user) =>
            int.Parse(user.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    }
}
