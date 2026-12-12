using Adopciones.Application.DTOs;
using Adopciones.Application.Interfaces;

namespace Adopciones.Application.Services;

// Consulta el catálogo de especies mediante el repositorio y prepara los datos de respuesta.
public sealed class EspecieService : IEspecieService
{
    private readonly IEspecieRepository _especieRepository;

    public EspecieService(IEspecieRepository especieRepository)
    {
        _especieRepository = especieRepository;
    }

    public async Task<IReadOnlyList<EspecieResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var especies = await _especieRepository.GetAllAsync(cancellationToken);
        return especies.Select(e => new EspecieResponse(e.Id, e.Nombre)).ToList();
    }
}
