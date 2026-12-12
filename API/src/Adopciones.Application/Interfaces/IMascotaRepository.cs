using Adopciones.Application.Common;
using Adopciones.Application.DTOs;
using Adopciones.Domain.Entities;

namespace Adopciones.Application.Interfaces;

// Define las operaciones de consulta, paginación y persistencia de mascotas que necesita la aplicación.
public interface IMascotaRepository
{
    Task<Mascota?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Mascota?> GetByIdWithEspecieAsync(int id, CancellationToken cancellationToken = default);

    Task<PagedResult<Mascota>> GetPagedAsync(MascotaQuery query, CancellationToken cancellationToken = default);

    Task<Mascota> AddAsync(Mascota mascota, CancellationToken cancellationToken = default);

    Task UpdateAsync(Mascota mascota, CancellationToken cancellationToken = default);

    Task DeleteAsync(Mascota mascota, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
