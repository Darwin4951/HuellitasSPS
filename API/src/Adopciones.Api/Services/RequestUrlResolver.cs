using Microsoft.AspNetCore.Http;

namespace Adopciones.Api.Services;

// Convierte las rutas relativas de los archivos en URLs absolutas.
// Usa la dirección base configurada o el esquema y el host de la solicitud.
public sealed class RequestUrlResolver : IUrlResolver
{
    private readonly string? _baseUrl;

    public RequestUrlResolver(IConfiguration configuration)
    {
        _baseUrl = configuration["BaseUrl"];
    }

    public string? Resolve(HttpRequest request, string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return null;
        }

        var ruta = relativePath.Replace('\\', '/');
        if (!ruta.StartsWith('/'))
        {
            ruta = "/" + ruta;
        }

        if (!string.IsNullOrWhiteSpace(_baseUrl))
        {
            var baseUri = new Uri(_baseUrl.TrimEnd('/') + "/", UriKind.Absolute);
            return new Uri(baseUri, ruta.TrimStart('/')).ToString();
        }

        return $"{request.Scheme}://{request.Host.ToUriComponent()}{ruta}";
    }
}
