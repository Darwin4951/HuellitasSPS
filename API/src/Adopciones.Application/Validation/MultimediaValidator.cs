namespace Adopciones.Application.Validation;

// Devuelve el formato aceptado de un archivo o los detalles del motivo por el que se rechazó.
public sealed record MultimediaValidationResult(
    bool IsValid,
    int StatusCode,
    string Title,
    string Detail,
    string? Extension = null,
    string? ContentType = null)
{
    public static MultimediaValidationResult Ok(string extension, string contentType) =>
        new(true, 200, string.Empty, string.Empty, extension, contentType);

    public static MultimediaValidationResult Error(int statusCode, string title, string detail) =>
        new(false, statusCode, title, detail);
}

// Comprueba el tamaño, la extensión, el tipo MIME y la firma del archivo antes de guardarlo.
public static class MultimediaValidator
{
    public const long MaxImageBytes = 5L * 1024 * 1024;
    public const long MaxVideoBytes = 30L * 1024 * 1024;

    public static MultimediaValidationResult ValidateImage(
        string fileName,
        string contentType,
        byte[] content)
    {
        if (content.Length == 0)
        {
            return MultimediaValidationResult.Error(400, "Archivo vacío", "El archivo enviado no contiene datos.");
        }

        if (content.Length > MaxImageBytes)
        {
            return MultimediaValidationResult.Error(
                413,
                "Archivo demasiado grande",
                "La imagen no puede superar 5 MB.");
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var mime = (contentType ?? string.Empty).Trim().ToLowerInvariant();

        if (extension is ".jpg" or ".jpeg" && mime == "image/jpeg" && TieneFirma(content, 0xFF, 0xD8, 0xFF))
        {
            return MultimediaValidationResult.Ok(".jpg", "image/jpeg");
        }

        if (extension == ".png" && mime == "image/png" &&
            TieneFirma(content, 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A))
        {
            return MultimediaValidationResult.Ok(".png", "image/png");
        }

        if (extension == ".webp" && mime == "image/webp" &&
            TieneFirmaAscii(content, 0, "RIFF") && TieneFirmaAscii(content, 8, "WEBP"))
        {
            return MultimediaValidationResult.Ok(".webp", "image/webp");
        }

        return MultimediaValidationResult.Error(
            415,
            "Formato de imagen no permitido",
            "Se permiten imágenes JPG, PNG o WebP cuya extensión, Content-Type y firma coincidan.");
    }

    public static MultimediaValidationResult ValidateVideo(
        string fileName,
        string contentType,
        byte[] content)
    {
        if (content.Length == 0)
        {
            return MultimediaValidationResult.Error(400, "Archivo vacío", "El archivo enviado no contiene datos.");
        }

        if (content.Length > MaxVideoBytes)
        {
            return MultimediaValidationResult.Error(
                413,
                "Archivo demasiado grande",
                "El video no puede superar 30 MB.");
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        var mime = (contentType ?? string.Empty).Trim().ToLowerInvariant();

        if (extension == ".mp4" && mime == "video/mp4" && TieneFirmaAscii(content, 4, "ftyp"))
        {
            return MultimediaValidationResult.Ok(".mp4", "video/mp4");
        }

        return MultimediaValidationResult.Error(
            415,
            "Formato de video no permitido",
            "Se permiten videos MP4 (video/mp4) con firma ISO BMFT 'ftyp'.");
    }

    private static bool TieneFirma(byte[] contenido, params byte[] firma) =>
        contenido.Length >= firma.Length && firma.SequenceEqual(contenido.Take(firma.Length));

    private static bool TieneFirmaAscii(byte[] contenido, int offset, string texto)
    {
        if (contenido.Length < offset + texto.Length)
        {
            return false;
        }

        for (var i = 0; i < texto.Length; i++)
        {
            if (contenido[offset + i] != (byte)texto[i])
            {
                return false;
            }
        }

        return true;
    }
}
