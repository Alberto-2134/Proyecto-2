using System.ComponentModel.DataAnnotations;

namespace EcosistemaAcademico.Models.Validaciones
{
    /// <summary>
    /// Rechaza cualquier valor que no pertenezca al catálogo indicado (ver <see cref="Catalogos"/>).
    /// Un valor vacío se deja pasar: para exigirlo se combina con [Required].
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class EnCatalogoAttribute : ValidationAttribute
    {
        public string Catalogo { get; }

        public EnCatalogoAttribute(string catalogo)
        {
            Catalogo = catalogo;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is not string texto || string.IsNullOrWhiteSpace(texto))
                return ValidationResult.Success;

            if (Catalogos.Obtener(Catalogo).Contains(texto.Trim()))
                return ValidationResult.Success;

            var mensaje = ErrorMessage
                ?? $"\"{texto}\" no es un valor válido para {context.DisplayName}. Elige una opción de la lista.";
            return new ValidationResult(mensaje, new[] { context.MemberName! });
        }
    }

    /// <summary>La fecha no puede ser posterior al día de hoy.</summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class NoFuturaAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is DateTime fecha && fecha.Date > DateTime.Today)
                return new ValidationResult(ErrorMessage ?? $"{context.DisplayName} no puede ser una fecha futura",
                    new[] { context.MemberName! });
            return ValidationResult.Success;
        }
    }
}
