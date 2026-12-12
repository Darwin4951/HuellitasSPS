using Adopciones.Application.Common;
using Adopciones.Application.Interfaces;

namespace Adopciones.Infrastructure.Storage;

// Guarda y elimina las imágenes y videos en la carpeta de archivos de cada mascota.
// Convierte las rutas relativas del catálogo en rutas físicas dentro de wwwroot.
internal sealed class FileStorage : IFileStorage
{
    private const string PrefijoRuta = "uploads/mascotas/";

    private readonly string _webRootPath;

    public FileStorage(string webRootPath)
    {
        _webRootPath = Path.GetFullPath(webRootPath);
    }

    public async Task<string> SaveAsync(
        int mascotaId,
        StoredFileKind kind,
        byte[] content,
        string extension,
        CancellationToken cancellationToken = default)
    {
        var carpeta = Path.Combine(_webRootPath, "uploads", "mascotas", mascotaId.ToString());
        Directory.CreateDirectory(carpeta);

        var prefijo = kind == StoredFileKind.Imagen ? "imagen" : "video";
        var nombreArchivo = $"{prefijo}_{Guid.NewGuid():N}{extension}";
        var rutaFisica = Path.Combine(carpeta, nombreArchivo);

        await File.WriteAllBytesAsync(rutaFisica, content, cancellationToken);

        return $"/uploads/mascotas/{mascotaId}/{nombreArchivo}";
    }

    public Task DeleteAsync(string? relativePath, CancellationToken cancellationToken = default)
    {
        var rutaFisica = GetPhysicalPath(relativePath);
        if (rutaFisica is null)
        {
            return Task.CompletedTask;
        }

        try
        {
            if (File.Exists(rutaFisica))
            {
                File.Delete(rutaFisica);
            }

            var directorio = Path.GetDirectoryName(rutaFisica);
            if (!string.IsNullOrEmpty(directorio) &&
                Directory.Exists(directorio) &&
                !Directory.EnumerateFileSystemEntries(directorio).Any())
            {
                Directory.Delete(directorio);
            }
        }
        catch (DirectoryNotFoundException)
        {
            // El directorio ya no existe; la operación es idempotente.
        }
        catch (IOException)
        {
            // Otro archivo puede estar en uso; los archivos de esta mascota ya se borraron.
        }

        return Task.CompletedTask;
    }

    public string? GetPhysicalPath(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return null;
        }

        var rutaNormalizada = relativePath.Replace('\\', '/').TrimStart('/');
        if (!rutaNormalizada.StartsWith(PrefijoRuta, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var rutaFisica = Path.GetFullPath(
            Path.Combine(_webRootPath, rutaNormalizada.Replace('/', Path.DirectorySeparatorChar)));

        var raiz = Path.TrimEndingDirectorySeparator(_webRootPath) + Path.DirectorySeparatorChar;
        if (!rutaFisica.StartsWith(raiz, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return rutaFisica;
    }
}
