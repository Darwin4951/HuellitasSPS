using Adopciones.Domain.Entities;

namespace Adopciones.Application.Interfaces;

// Define las consultas para listar las especies y buscar una por su identificador.
public interface IEspecieRepository
{
    Task<IReadOnlyList<Especie>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Especie?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
