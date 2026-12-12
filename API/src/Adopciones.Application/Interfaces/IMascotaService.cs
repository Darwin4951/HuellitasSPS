using Adopciones.Application.Common;
using Adopciones.Application.DTOs;

namespace Adopciones.Application.Interfaces;

// Define las operaciones que los controladores pueden solicitar sobre mascotas y sus archivos.
public interface IMascotaService
{
    Task<MascotaResponse> CreateAsync(CreateMascotaDto dto, CancellationToken cancellationToken = default);

    Task<PagedResponse<MascotaResponse>> GetPagedAsync(MascotaQuery query, CancellationToken cancellationToken = default);

    Task<MascotaResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<MascotaResponse> UpdateAsync(int id, UpdateMascotaDto dto, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<MascotaResponse> ChangeEstadoAsync(int id, ChangeEstadoDto dto, CancellationToken cancellationToken = default);

    Task<MascotaResponse> SetImagenAsync(int id, FileUpload upload, CancellationToken cancellationToken = default);

    Task<StoredFile> GetImagenAsync(int id, CancellationToken cancellationToken = default);

    Task DeleteImagenAsync(int id, CancellationToken cancellationToken = default);

    Task<MascotaResponse> SetVideoAsync(int id, FileUpload upload, CancellationToken cancellationToken = default);

    Task<StoredFile> GetVideoAsync(int id, CancellationToken cancellationToken = default);

    Task DeleteVideoAsync(int id, CancellationToken cancellationToken = default);
}
