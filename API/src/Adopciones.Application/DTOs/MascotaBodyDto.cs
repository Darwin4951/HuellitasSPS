using System.ComponentModel.DataAnnotations;
using Adopciones.Application.Validation;
using Adopciones.Domain.Enums;

namespace Adopciones.Application.DTOs;

// Reúne los datos de entrada y las validaciones que comparten el registro y la edición de mascotas.
public abstract class MascotaBodyDto
{
    [Required(ErrorMessage = "Nombre es obligatorio.")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "Nombre debe tener entre 1 y 50 caracteres.")]
    public string? Nombre { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "EspecieId debe ser mayor a cero.")]
    public int EspecieId { get; set; }

    [StringLength(50, ErrorMessage = "Raza no puede superar 50 caracteres.")]
    public string? Raza { get; set; } = "Mestizo";

    [Range(0, 300, ErrorMessage = "EdadMeses debe estar entre 0 y 300.")]
    public int EdadMeses { get; set; }

    [Required(ErrorMessage = "Sexo es obligatorio.")]
    [ValidEnum(typeof(Sexo))]
    public string? Sexo { get; set; }

    [Required(ErrorMessage = "Tamano es obligatorio.")]
    [ValidEnum(typeof(Tamano))]
    public string? Tamano { get; set; }

    // bool? + [Required]: si el cliente no envía el campo se responde 400
    // en lugar de asumir "false" sin avisar (el documento los pide obligatorios).
    [Required(ErrorMessage = "Vacunada es obligatorio.")]
    public bool? Vacunada { get; set; }

    [Required(ErrorMessage = "Esterilizada es obligatorio.")]
    public bool? Esterilizada { get; set; }

    [Required(ErrorMessage = "Historia es obligatoria.")]
    [StringLength(1500, MinimumLength = 1, ErrorMessage = "Historia debe tener entre 1 y 1500 caracteres.")]
    public string? Historia { get; set; }
}
