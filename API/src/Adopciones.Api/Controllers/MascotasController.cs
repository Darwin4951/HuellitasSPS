using Adopciones.Api.Filters;
using Adopciones.Api.Services;
using Adopciones.Application.Common;
using Adopciones.Application.DTOs;
using Adopciones.Application.Exceptions;
using Adopciones.Application.Interfaces;
using Adopciones.Application.Validation;
using Microsoft.AspNetCore.Mvc;

namespace Adopciones.Api.Controllers;

// Controlador de mascotas: expone /api/mascotas.
// - CRUD de la ficha (GET, POST, PUT, DELETE) y cambio de estado (PATCH).
// - Subida, descarga y borrado de la foto y el video de cada mascota.
// No contiene reglas de negocio: valida la entrada HTTP, llama a IMascotaService
// y convierte las rutas de archivos en URLs completas antes de responder.
[ApiController]
[Route("api/mascotas")]
public sealed class MascotasController : ControllerBase
{
    private const long TamanoMaximoSolicitud = 35L * 1024 * 1024;
    private const int MaximoBase64Imagen = ((int)MultimediaValidator.MaxImageBytes + 2) / 3 * 4;
    private const long MaximoJsonImagen = MaximoBase64Imagen + 1024L;

    private readonly IMascotaService _mascotaService;
    private readonly IUrlResolver _urlResolver;

    public MascotasController(IMascotaService mascotaService, IUrlResolver urlResolver)
    {
        _mascotaService = mascotaService;
        _urlResolver = urlResolver;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<MascotaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<MascotaResponse>>> Get(
        [FromQuery] MascotaQuery query,
        CancellationToken cancellationToken)
    {
        var resultado = await _mascotaService.GetPagedAsync(query, cancellationToken);
        return Ok(ATravesDe(resultado));
    }

    [HttpGet("{id:int}", Name = "GetMascota")]
    [ProducesResponseType(typeof(MascotaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MascotaResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var mascota = await _mascotaService.GetByIdAsync(id, cancellationToken);
        return Ok(ATravesDe(mascota));
    }

    [HttpPost]
    [ProducesResponseType(typeof(MascotaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MascotaResponse>> Post(
        [FromBody] CreateMascotaDto dto,
        CancellationToken cancellationToken)
    {
        var creada = await _mascotaService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = creada.Id }, ATravesDe(creada));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(MascotaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MascotaResponse>> Put(
        int id,
        [FromBody] UpdateMascotaDto dto,
        CancellationToken cancellationToken)
    {
        var actualizada = await _mascotaService.UpdateAsync(id, dto, cancellationToken);
        return Ok(ATravesDe(actualizada));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _mascotaService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType(typeof(MascotaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MascotaResponse>> PatchEstado(
        int id,
        [FromBody] ChangeEstadoDto dto,
        CancellationToken cancellationToken)
    {
        var mascota = await _mascotaService.ChangeEstadoAsync(id, dto, cancellationToken);
        return Ok(ATravesDe(mascota));
    }

    [HttpPut("{id:int}/imagen")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(TamanoMaximoSolicitud)]
    [LimiteTamanoArchivo(TamanoMaximoSolicitud)]
    [ProducesResponseType(typeof(MascotaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public async Task<ActionResult<MascotaResponse>> PutImagen(
        int id,
        IFormFile archivo,
        CancellationToken cancellationToken)
    {
        var carga = await LeerArchivoAsync(archivo, cancellationToken);
        var mascota = await _mascotaService.SetImagenAsync(id, carga, cancellationToken);
        return Ok(ATravesDe(mascota));
    }

    [HttpPut("{id:int}/imagen-base64")]
    [Consumes("application/json")]
    [RequestSizeLimit(MaximoJsonImagen)]
    [ProducesResponseType(typeof(MascotaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public async Task<ActionResult<MascotaResponse>> PutImagenBase64(
        int id,
        [FromBody] ImagenBase64Dto solicitud,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(solicitud.ImagenBase64))
        {
            return Problem(statusCode: 400, title: "Imagen requerida",
                detail: "Envía el JPEG codificado en el campo imagenBase64.");
        }
        if (solicitud.ImagenBase64.Length > MaximoBase64Imagen)
        {
            return Problem(statusCode: 413, title: "Imagen demasiado grande",
                detail: "El JPEG debe pesar como máximo 5 MB antes de codificarlo.");
        }

        byte[] contenido;
        try
        {
            contenido = Convert.FromBase64String(solicitud.ImagenBase64);
        }
        catch (FormatException)
        {
            return Problem(statusCode: 400, title: "Base64 inválido",
                detail: "Envía solo el contenido Base64, sin prefijo data:.");
        }

        var imagen = new FileUpload(contenido, "foto.jpg", "image/jpeg");
        var mascota = await _mascotaService.SetImagenAsync(id, imagen, cancellationToken);
        return Ok(ATravesDe(mascota));
    }

    [HttpGet("{id:int}/imagen")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetImagen(int id, CancellationToken cancellationToken)
    {
        var archivo = await _mascotaService.GetImagenAsync(id, cancellationToken);
        return PhysicalFile(archivo.PhysicalPath, archivo.ContentType);
    }

    [HttpDelete("{id:int}/imagen")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteImagen(int id, CancellationToken cancellationToken)
    {
        await _mascotaService.DeleteImagenAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:int}/video")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(TamanoMaximoSolicitud)]
    [LimiteTamanoArchivo(TamanoMaximoSolicitud)]
    [ProducesResponseType(typeof(MascotaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
    public async Task<ActionResult<MascotaResponse>> PutVideo(
        int id,
        IFormFile archivo,
        CancellationToken cancellationToken)
    {
        var carga = await LeerArchivoAsync(archivo, cancellationToken);
        var mascota = await _mascotaService.SetVideoAsync(id, carga, cancellationToken);
        return Ok(ATravesDe(mascota));
    }

    [HttpGet("{id:int}/video")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status206PartialContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetVideo(int id, CancellationToken cancellationToken)
    {
        var archivo = await _mascotaService.GetVideoAsync(id, cancellationToken);
        return PhysicalFile(
            archivo.PhysicalPath,
            archivo.ContentType,
            enableRangeProcessing: true);
    }

    [HttpDelete("{id:int}/video")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteVideo(int id, CancellationToken cancellationToken)
    {
        await _mascotaService.DeleteVideoAsync(id, cancellationToken);
        return NoContent();
    }

    // ----- Métodos auxiliares -----

    // Completa las URLs de foto y video de cada mascota del listado.
    private PagedResponse<MascotaResponse> ATravesDe(PagedResponse<MascotaResponse> respuesta) =>
        respuesta with
        {
            Items = respuesta.Items.Select(mascota => ATravesDe(mascota)).ToList()
        };

    // Convierte FotoUrl y VideoUrl de ruta relativa a URL absoluta (ej. http://10.0.2.2:5000/uploads/...).
    private MascotaResponse ATravesDe(MascotaResponse mascota) =>
        mascota with
        {
            FotoUrl = _urlResolver.Resolve(Request, mascota.FotoUrl),
            VideoUrl = _urlResolver.Resolve(Request, mascota.VideoUrl)
        };

    // Lee el archivo multipart recibido y lo pasa a memoria para validarlo y guardarlo.
    private static async Task<FileUpload> LeerArchivoAsync(
        IFormFile archivo,
        CancellationToken cancellationToken)
    {
        if (archivo is null || archivo.Length == 0)
        {
            throw new FileValidationException(
                StatusCodes.Status400BadRequest,
                "Archivo vacío",
                "Debe enviar un archivo no vacío en el campo 'archivo'.");
        }

        using var memoria = new MemoryStream();
        await archivo.CopyToAsync(memoria, cancellationToken);
        return new FileUpload(memoria.ToArray(), archivo.FileName, archivo.ContentType);
    }
}
