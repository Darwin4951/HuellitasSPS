using Adopciones.Application.Common;
using Adopciones.Application.DTOs;
using Adopciones.Application.Exceptions;
using Adopciones.Application.Interfaces;
using Adopciones.Application.Validation;
using Adopciones.Domain.Entities;
using Adopciones.Domain.Enums;

namespace Adopciones.Application.Services;

// Coordina el registro, la consulta, la edición y la baja de mascotas.
// Aplica las reglas de estado y usa los repositorios y el almacenamiento para gestionar imágenes y videos.
public sealed class MascotaService : IMascotaService
{
    private readonly IMascotaRepository _mascotaRepository;
    private readonly IEspecieRepository _especieRepository;
    private readonly IFileStorage _fileStorage;

    public MascotaService(
        IMascotaRepository mascotaRepository,
        IEspecieRepository especieRepository,
        IFileStorage fileStorage)
    {
        _mascotaRepository = mascotaRepository;
        _especieRepository = especieRepository;
        _fileStorage = fileStorage;
    }

    public async Task<MascotaResponse> CreateAsync(
        CreateMascotaDto dto,
        CancellationToken cancellationToken = default)
    {
        var especie = await ObtenerEspecieAsync(dto.EspecieId, cancellationToken);

        var mascota = new Mascota(
            dto.Nombre!,
            dto.EspecieId,
            dto.Raza,
            dto.EdadMeses,
            ParseEnum<Sexo>(dto.Sexo!, "Sexo"),
            ParseEnum<Tamano>(dto.Tamano!, "Tamano"),
            dto.Vacunada!.Value,
            dto.Esterilizada!.Value,
            dto.Historia!);

        await _mascotaRepository.AddAsync(mascota, cancellationToken);
        return Map(mascota, especie);
    }

    public async Task<PagedResponse<MascotaResponse>> GetPagedAsync(
        MascotaQuery query,
        CancellationToken cancellationToken = default)
    {
        var paged = await _mascotaRepository.GetPagedAsync(query, cancellationToken);
        var items = paged.Items.Select(mascota => Map(mascota)).ToList();

        return new PagedResponse<MascotaResponse>(
            items,
            paged.Page,
            paged.PageSize,
            paged.Total,
            paged.TotalPages);
    }

    public async Task<MascotaResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var mascota = await _mascotaRepository.GetByIdWithEspecieAsync(id, cancellationToken)
            ?? throw new NotFoundException($"No existe la mascota con Id {id}.");

        return Map(mascota);
    }

    public async Task<MascotaResponse> UpdateAsync(
        int id,
        UpdateMascotaDto dto,
        CancellationToken cancellationToken = default)
    {
        var mascota = await _mascotaRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"No existe la mascota con Id {id}.");

        var especie = await ObtenerEspecieAsync(dto.EspecieId, cancellationToken);

        mascota.Actualizar(
            dto.Nombre!,
            dto.EspecieId,
            dto.Raza,
            dto.EdadMeses,
            ParseEnum<Sexo>(dto.Sexo!, "Sexo"),
            ParseEnum<Tamano>(dto.Tamano!, "Tamano"),
            dto.Vacunada!.Value,
            dto.Esterilizada!.Value,
            dto.Historia!);

        await _mascotaRepository.UpdateAsync(mascota, cancellationToken);
        return Map(mascota, especie);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var mascota = await _mascotaRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"No existe la mascota con Id {id}.");

        var foto = mascota.FotoRuta;
        var video = mascota.VideoRuta;

        await _mascotaRepository.DeleteAsync(mascota, cancellationToken);
        await _fileStorage.DeleteAsync(foto, cancellationToken);
        await _fileStorage.DeleteAsync(video, cancellationToken);
    }

    public async Task<MascotaResponse> ChangeEstadoAsync(
        int id,
        ChangeEstadoDto dto,
        CancellationToken cancellationToken = default)
    {
        var mascota = await _mascotaRepository.GetByIdWithEspecieAsync(id, cancellationToken)
            ?? throw new NotFoundException($"No existe la mascota con Id {id}.");

        mascota.CambiarEstado(ParseEnum<EstadoMascota>(dto.Estado!, "Estado"));

        await _mascotaRepository.UpdateAsync(mascota, cancellationToken);
        return Map(mascota);
    }

    public async Task<MascotaResponse> SetImagenAsync(
        int id,
        FileUpload upload,
        CancellationToken cancellationToken = default)
    {
        var validacion = MultimediaValidator.ValidateImage(
            upload.FileName,
            upload.ContentType,
            upload.Content);

        AsegurarArchivoValido(validacion);

        var mascota = await _mascotaRepository.GetByIdWithEspecieAsync(id, cancellationToken)
            ?? throw new NotFoundException($"No existe la mascota con Id {id}.");

        var nuevaRuta = await _fileStorage.SaveAsync(
            id,
            StoredFileKind.Imagen,
            upload.Content,
            validacion.Extension!,
            cancellationToken);

        var rutaAnterior = mascota.FotoRuta;
        mascota.AsignarFoto(nuevaRuta);

        try
        {
            await _mascotaRepository.UpdateAsync(mascota, cancellationToken);
        }
        catch
        {
            await _fileStorage.DeleteAsync(nuevaRuta, cancellationToken);
            throw;
        }

        if (!string.Equals(rutaAnterior, nuevaRuta, StringComparison.Ordinal))
        {
            await _fileStorage.DeleteAsync(rutaAnterior, cancellationToken);
        }

        return Map(mascota);
    }

    public async Task<StoredFile> GetImagenAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var mascota = await _mascotaRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"No existe la mascota con Id {id}.");

        var ruta = mascota.FotoRuta;
        if (string.IsNullOrWhiteSpace(ruta))
        {
            throw new NotFoundException($"La mascota con Id {id} no tiene imagen.");
        }

        var rutaFisica = _fileStorage.GetPhysicalPath(ruta);
        if (rutaFisica is null || !File.Exists(rutaFisica))
        {
            throw new NotFoundException($"No se encontró el archivo de imagen de la mascota con Id {id}.");
        }

        return new StoredFile(rutaFisica, ContentTypePorExtension(ruta));
    }

    public async Task DeleteImagenAsync(int id, CancellationToken cancellationToken = default)
    {
        var mascota = await _mascotaRepository.GetByIdWithEspecieAsync(id, cancellationToken)
            ?? throw new NotFoundException($"No existe la mascota con Id {id}.");

        var ruta = mascota.FotoRuta;
        if (string.IsNullOrWhiteSpace(ruta))
        {
            throw new NotFoundException($"La mascota con Id {id} no tiene imagen.");
        }

        mascota.AsignarFoto(null);
        await _mascotaRepository.UpdateAsync(mascota, cancellationToken);
        await _fileStorage.DeleteAsync(ruta, cancellationToken);
    }

    public async Task<MascotaResponse> SetVideoAsync(
        int id,
        FileUpload upload,
        CancellationToken cancellationToken = default)
    {
        var validacion = MultimediaValidator.ValidateVideo(
            upload.FileName,
            upload.ContentType,
            upload.Content);

        AsegurarArchivoValido(validacion);

        var mascota = await _mascotaRepository.GetByIdWithEspecieAsync(id, cancellationToken)
            ?? throw new NotFoundException($"No existe la mascota con Id {id}.");

        var nuevaRuta = await _fileStorage.SaveAsync(
            id,
            StoredFileKind.Video,
            upload.Content,
            validacion.Extension!,
            cancellationToken);

        var rutaAnterior = mascota.VideoRuta;
        mascota.AsignarVideo(nuevaRuta);

        try
        {
            await _mascotaRepository.UpdateAsync(mascota, cancellationToken);
        }
        catch
        {
            await _fileStorage.DeleteAsync(nuevaRuta, cancellationToken);
            throw;
        }

        if (!string.Equals(rutaAnterior, nuevaRuta, StringComparison.Ordinal))
        {
            await _fileStorage.DeleteAsync(rutaAnterior, cancellationToken);
        }

        return Map(mascota);
    }

    public async Task<StoredFile> GetVideoAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var mascota = await _mascotaRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"No existe la mascota con Id {id}.");

        var ruta = mascota.VideoRuta;
        if (string.IsNullOrWhiteSpace(ruta))
        {
            throw new NotFoundException($"La mascota con Id {id} no tiene video.");
        }

        var rutaFisica = _fileStorage.GetPhysicalPath(ruta);
        if (rutaFisica is null || !File.Exists(rutaFisica))
        {
            throw new NotFoundException($"No se encontró el archivo de video de la mascota con Id {id}.");
        }

        return new StoredFile(rutaFisica, ContentTypePorExtension(ruta));
    }

    public async Task DeleteVideoAsync(int id, CancellationToken cancellationToken = default)
    {
        var mascota = await _mascotaRepository.GetByIdWithEspecieAsync(id, cancellationToken)
            ?? throw new NotFoundException($"No existe la mascota con Id {id}.");

        var ruta = mascota.VideoRuta;
        if (string.IsNullOrWhiteSpace(ruta))
        {
            throw new NotFoundException($"La mascota con Id {id} no tiene video.");
        }

        mascota.AsignarVideo(null);
        await _mascotaRepository.UpdateAsync(mascota, cancellationToken);
        await _fileStorage.DeleteAsync(ruta, cancellationToken);
    }

    // Busca la especie enviada en el cuerpo. Si no existe es un dato inválido
    // de la solicitud (400), no un recurso de la URL inexistente (404).
    private async Task<Especie> ObtenerEspecieAsync(int especieId, CancellationToken cancellationToken) =>
        await _especieRepository.GetByIdAsync(especieId, cancellationToken)
        ?? throw new AppValidationException(new Dictionary<string, string[]>
        {
            ["EspecieId"] = new[] { $"No existe la especie con Id {especieId}." }
        });

    private static void AsegurarArchivoValido(MultimediaValidationResult validacion)
    {
        if (!validacion.IsValid)
        {
            throw new FileValidationException(
                validacion.StatusCode,
                validacion.Title,
                validacion.Detail);
        }
    }

    private static MascotaResponse Map(Mascota mascota, Especie? especie = null) =>
        new(
            mascota.Id,
            mascota.Nombre,
            mascota.EspecieId,
            especie?.Nombre ?? mascota.Especie?.Nombre ?? string.Empty,
            mascota.Raza,
            mascota.EdadMeses,
            mascota.Sexo.ToString(),
            mascota.Tamano.ToString(),
            mascota.Vacunada,
            mascota.Esterilizada,
            mascota.Historia,
            mascota.Estado.ToString(),
            mascota.FotoRuta,
            mascota.VideoRuta);

    private static T ParseEnum<T>(string valor, string nombreCampo)
        where T : struct, Enum
    {
        if (ValidEnumAttribute.EsNombreValido(typeof(T), valor, out var resultado))
        {
            return (T)resultado!;
        }

        throw new AppValidationException(new Dictionary<string, string[]>
        {
            [nombreCampo] = new[] { $"El valor '{valor}' no es válido para {nombreCampo}." }
        });
    }

    private static string ContentTypePorExtension(string ruta)
    {
        var extension = Path.GetExtension(ruta).ToLowerInvariant();
        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            ".mp4" => "video/mp4",
            _ => "application/octet-stream"
        };
    }
}
