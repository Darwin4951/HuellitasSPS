using Adopciones.Application.Common;

namespace Adopciones.Application.Interfaces;

// Define cómo guardar o eliminar archivos de mascotas y cómo localizar un archivo guardado.
public interface IFileStorage
{
    Task<string> SaveAsync(
        int mascotaId,
        StoredFileKind kind,
        byte[] content,
        string extension,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(string? relativePath, CancellationToken cancellationToken = default);

    string? GetPhysicalPath(string? relativePath);
}
