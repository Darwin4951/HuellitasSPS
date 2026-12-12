namespace Adopciones.Application.Common;

// Agrupa el contenido, el nombre y el tipo MIME de un archivo recibido.
public sealed record FileUpload(byte[] Content, string FileName, string ContentType);

// Contiene la ruta física y el tipo MIME que necesita la API para devolver un archivo.
public sealed record StoredFile(string PhysicalPath, string ContentType);

// Distingue los dos tipos de archivo de una mascota, imagen y video.
public enum StoredFileKind
{
    Imagen,
    Video
}
