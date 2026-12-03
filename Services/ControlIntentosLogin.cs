using EcosistemaAcademico.Models;
using Microsoft.Extensions.Caching.Memory;

namespace EcosistemaAcademico.Services
{
    /// <summary>
    /// Limita los intentos de inicio de sesión: tras <see cref="Reglas.MaxIntentosLogin"/> fallos
    /// seguidos con el mismo correo, ese correo queda bloqueado
    /// <see cref="Reglas.MinutosBloqueoLogin"/> minutos.
    /// Se controla por correo (exista o no la cuenta) para no revelar qué correos están registrados.
    /// </summary>
    public class ControlIntentosLogin
    {
        private readonly IMemoryCache _cache;
        private readonly TimeProvider _reloj;
        private readonly object _candado = new();

        public ControlIntentosLogin(IMemoryCache cache, TimeProvider reloj)
        {
            _cache = cache;
            _reloj = reloj;
        }

        private sealed class Registro
        {
            public int Fallos;
            public DateTimeOffset? BloqueadoHasta;
        }

        private static string Clave(string correo) => "login:" + correo.Trim().ToLowerInvariant();

        /// <summary>Tiempo que falta para poder volver a intentarlo, o null si no está bloqueado.</summary>
        public TimeSpan? TiempoBloqueoRestante(string correo)
        {
            lock (_candado)
            {
                if (_cache.TryGetValue(Clave(correo), out Registro? r) && r!.BloqueadoHasta is { } hasta)
                {
                    var resta = hasta - _reloj.GetUtcNow();
                    if (resta > TimeSpan.Zero) return resta;
                    _cache.Remove(Clave(correo)); // el bloqueo ya venció: empieza de cero
                }
                return null;
            }
        }

        /// <summary>Registra un intento fallido y devuelve cuántos intentos le quedan (0 = bloqueado).</summary>
        public int RegistrarFallo(string correo)
        {
            lock (_candado)
            {
                var clave = Clave(correo);
                var r = _cache.Get<Registro>(clave) ?? new Registro();
                r.Fallos++;
                if (r.Fallos >= Reglas.MaxIntentosLogin)
                    r.BloqueadoHasta = _reloj.GetUtcNow().AddMinutes(Reglas.MinutosBloqueoLogin);

                // Los fallos sueltos se olvidan tras un tiempo sin intentos
                _cache.Set(clave, r, TimeSpan.FromMinutes(Reglas.MinutosBloqueoLogin * 2));
                return Math.Max(0, Reglas.MaxIntentosLogin - r.Fallos);
            }
        }

        public void Reiniciar(string correo)
        {
            lock (_candado) { _cache.Remove(Clave(correo)); }
        }

        public static string TextoEspera(TimeSpan resta)
        {
            var minutos = (int)Math.Ceiling(resta.TotalMinutes);
            return minutos <= 1 ? "1 minuto" : $"{minutos} minutos";
        }
    }
}
