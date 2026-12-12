namespace Adopciones.Application.DTOs;

// Cuerpo JSON del endpoint PUT /api/mascotas/{id}/imagen-base64.
// Trae una foto JPEG codificada en Base64 (sin el prefijo "data:").
public sealed record ImagenBase64Dto(string? ImagenBase64);
