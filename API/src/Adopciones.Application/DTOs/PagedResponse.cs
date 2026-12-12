namespace Adopciones.Application.DTOs;

// Representa la respuesta del catálogo con los resultados, la página, su tamaño y los totales.
public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int Total,
    int TotalPages);
