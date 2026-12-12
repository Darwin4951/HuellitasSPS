using System.Text.Json;
using System.Text.Json.Serialization;
using Adopciones.Application.Exceptions;
using Adopciones.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Adopciones.Api.Middleware;

// Manejo central de errores: atrapa cualquier excepción de la solicitud y responde
// con un JSON ProblemDetails y el código HTTP adecuado:
//   AppValidationException / DomainException / ArgumentException -> 400
//   NotFoundException -> 404, FileValidationException -> el código que indique (400/413/415)
//   cualquier otra -> 500 (y se registra en el log del servidor).
// Gracias a esto los controladores no necesitan try/catch.
public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // El cliente cerró la conexión (por ejemplo, salió de la pantalla):
            // no es un error del servidor y no hay a quién responder.
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }

            if (ex is not (AppValidationException or NotFoundException or DomainException
                or FileValidationException or ArgumentException
                or BadHttpRequestException { StatusCode: StatusCodes.Status413PayloadTooLarge }))
            {
                _logger.LogError(ex, "Error no controlado al procesar {Method} {Path}",
                    context.Request.Method, context.Request.Path);
            }

            await EscribirProblemDetailsAsync(context, ex);
        }
    }

    private static async Task EscribirProblemDetailsAsync(HttpContext context, Exception ex)
    {
        var status = StatusCodes.Status500InternalServerError;
        var title = "Error interno del servidor";
        var detail = "Ocurrió un error inesperado.";
        IReadOnlyDictionary<string, string[]>? errores = null;

        switch (ex)
        {
            case AppValidationException validacion:
                status = StatusCodes.Status400BadRequest;
                title = "Validación fallida";
                detail = validacion.Message;
                errores = validacion.Errors;
                break;

            case NotFoundException noEncontrado:
                status = StatusCodes.Status404NotFound;
                title = "No encontrado";
                detail = noEncontrado.Message;
                break;

            case DomainException dominio:
                // El documento del proyecto exige 400 para una regla de negocio inválida.
                status = StatusCodes.Status400BadRequest;
                title = "Regla de negocio inválida";
                detail = dominio.Message;
                break;

            case FileValidationException archivo:
                status = archivo.StatusCode;
                title = archivo.Title;
                detail = archivo.Message;
                break;

            case BadHttpRequestException { StatusCode: StatusCodes.Status413PayloadTooLarge }:
                status = StatusCodes.Status413PayloadTooLarge;
                title = "Solicitud demasiado grande";
                detail = "Reduce el tamaño del archivo e inténtalo de nuevo.";
                break;

            case ArgumentException argumento:
                status = StatusCodes.Status400BadRequest;
                title = "Datos inválidos";
                detail = argumento.Message;
                break;
        }

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json; charset=utf-8";

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        if (errores is not null)
        {
            problem.Extensions["errors"] = errores;
        }

        var json = JsonSerializer.Serialize(problem, JsonOptions);
        await context.Response.WriteAsync(json, context.RequestAborted);
    }
}
