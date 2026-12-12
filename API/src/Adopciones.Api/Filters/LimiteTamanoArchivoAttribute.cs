using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Adopciones.Api.Filters;

// Filtro para los endpoints que reciben archivos (imagen y video).
// Revisa el encabezado Content-Length ANTES de leer el formulario: si la solicitud
// supera el límite responde 413 (Payload Too Large) con ProblemDetails.
// Sin este filtro, ASP.NET Core respondería 400 al no poder leer un cuerpo tan grande,
// y el documento del proyecto exige 413 cuando el archivo excede el tamaño.
[AttributeUsage(AttributeTargets.Method)]
public sealed class LimiteTamanoArchivoAttribute : Attribute, IResourceFilter
{
    private readonly long _maximoBytes;

    public LimiteTamanoArchivoAttribute(long maximoBytes)
    {
        _maximoBytes = maximoBytes;
    }

    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        var tamano = context.HttpContext.Request.ContentLength;
        if (tamano is null || tamano <= _maximoBytes)
        {
            return;
        }

        context.Result = new ObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status413PayloadTooLarge,
            Title = "Archivo demasiado grande",
            Detail = "La imagen no puede superar 5 MB y el video no puede superar 30 MB.",
            Instance = context.HttpContext.Request.Path
        })
        {
            StatusCode = StatusCodes.Status413PayloadTooLarge,
            ContentTypes = { "application/problem+json" }
        };
    }

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
    }
}
