using Adopciones.Application.DTOs;
using Adopciones.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Adopciones.Api.Controllers;

// Expone GET /api/especies para consultar el catálogo que se usa al registrar o filtrar mascotas.
[ApiController]
[Route("api/especies")]
public sealed class EspeciesController : ControllerBase
{
    private readonly IEspecieService _especieService;

    public EspeciesController(IEspecieService especieService)
    {
        _especieService = especieService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EspecieResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EspecieResponse>>> Get(
        CancellationToken cancellationToken)
    {
        return Ok(await _especieService.GetAllAsync(cancellationToken));
    }
}
