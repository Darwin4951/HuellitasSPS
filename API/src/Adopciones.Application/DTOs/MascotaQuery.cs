using System.ComponentModel.DataAnnotations;
using Adopciones.Application.Validation;
using Adopciones.Domain.Enums;

namespace Adopciones.Application.DTOs;

// Parámetros de la URL del listado GET /api/mascotas (búsqueda, filtros y paginación).
// Ejemplo: /api/mascotas?search=luna&especieId=1&tamano=Mediano&page=1&pageSize=10
// Si no se envía "estado", el catálogo muestra solo las mascotas Disponibles.
public sealed class MascotaQuery
{
    // Límites de paginación. PaginaMaxima evita que (page - 1) * pageSize se desborde.
    public const int PaginaMaxima = 100_000;
    public const int TamanoPaginaMaximo = 100;

    [StringLength(100, ErrorMessage = "Search no puede superar 100 caracteres.")]
    public string? Search { get; set; }

    [Range(1, PaginaMaxima, ErrorMessage = "Page debe estar entre 1 y 100000.")]
    public int Page { get; set; } = 1;

    [Range(1, TamanoPaginaMaximo, ErrorMessage = "PageSize debe estar entre 1 y 100.")]
    public int PageSize { get; set; } = 10;

    [Range(1, int.MaxValue, ErrorMessage = "EspecieId debe ser mayor a cero.")]
    public int? EspecieId { get; set; }

    [ValidEnum(typeof(Tamano))]
    public string? Tamano { get; set; }

    [ValidEnum(typeof(EstadoMascota))]
    public string? Estado { get; set; }
}
