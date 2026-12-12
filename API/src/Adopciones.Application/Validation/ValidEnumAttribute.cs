using System.ComponentModel.DataAnnotations;

namespace Adopciones.Application.Validation;

// Atributo de validación para campos de texto que representan un enum.
// Uso: [ValidEnum(typeof(Sexo))] -> solo acepta "Macho" o "Hembra" (sin importar mayúsculas).
// Rechaza números como "0" o "1" para que el contrato JSON use siempre los nombres.
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class ValidEnumAttribute : ValidationAttribute
{
    private readonly Type _enumType;

    public ValidEnumAttribute(Type enumType)
    {
        _enumType = enumType;
    }

    // Indica si el texto es el nombre de un valor del enum (no acepta números).
    public static bool EsNombreValido(Type enumType, string? texto, out object? valor)
    {
        valor = null;
        if (string.IsNullOrWhiteSpace(texto) || int.TryParse(texto, out _))
        {
            return false;
        }

        return Enum.TryParse(enumType, texto.Trim(), ignoreCase: true, out valor)
            && Enum.IsDefined(enumType, valor!);
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Los campos vacíos se dejan pasar: [Required] decide si son obligatorios.
        if (value is null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return ValidationResult.Success;
        }

        if (EsNombreValido(_enumType, value.ToString(), out _))
        {
            return ValidationResult.Success;
        }

        var valores = string.Join(", ", Enum.GetNames(_enumType));
        var nombreMiembro = validationContext.MemberName ?? string.Empty;
        return new ValidationResult(
            $"El valor debe ser uno de: {valores}.",
            new[] { nombreMiembro });
    }
}
