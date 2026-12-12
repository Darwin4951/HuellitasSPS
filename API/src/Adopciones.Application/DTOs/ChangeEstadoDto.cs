using System.ComponentModel.DataAnnotations;
using Adopciones.Application.Validation;
using Adopciones.Domain.Enums;

namespace Adopciones.Application.DTOs;

// Recibe y valida el nuevo estado en la solicitud que cambia solo el estado de la mascota.
public sealed class ChangeEstadoDto
{
    [Required(ErrorMessage = "Estado es obligatorio.")]
    [ValidEnum(typeof(EstadoMascota))]
    public string? Estado { get; set; }
}
