using Microsoft.AspNetCore.Http;

namespace Adopciones.Api.Services;

// Define cómo obtener una URL pública para una ruta de imagen o video.
public interface IUrlResolver
{
    string? Resolve(HttpRequest request, string? relativePath);
}
