namespace Adopciones.Application.Exceptions;

// Indica que el recurso solicitado no existe. La API responde con HTTP 404.
public sealed class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

// Comunica un error de validación de la aplicación y agrupa los mensajes por campo.
public sealed class AppValidationException : Exception
{
    public AppValidationException(string message)
        : this(new Dictionary<string, string[]> { ["General"] = new[] { message } })
    {
    }

    public AppValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("La solicitud contiene datos inválidos.")
    {
        Errors = errors;
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}

// Describe un archivo rechazado e incluye el estado HTTP y el título para la respuesta.
public sealed class FileValidationException : Exception
{
    public FileValidationException(int statusCode, string title, string message)
        : base(message)
    {
        StatusCode = statusCode;
        Title = title;
    }

    public int StatusCode { get; }

    public string Title { get; }
}
