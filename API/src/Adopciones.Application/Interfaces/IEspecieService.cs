using Adopciones.Application.DTOs;

namespace Adopciones.Application.Interfaces;

// Define la operación que devuelve el catálogo de especies a la API.
public interface IEspecieService
{
    Task<IReadOnlyList<EspecieResponse>> GetAllAsync(CancellationToken cancellationToken = default);
}
