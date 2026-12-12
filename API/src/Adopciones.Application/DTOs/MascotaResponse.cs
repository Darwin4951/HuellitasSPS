namespace Adopciones.Application.DTOs;

// Reúne los datos de una ficha de mascota, su especie, estado y referencias a foto y video.
public sealed record MascotaResponse(
    int Id,
    string Nombre,
    int EspecieId,
    string EspecieNombre,
    string Raza,
    int EdadMeses,
    string Sexo,
    string Tamano,
    bool Vacunada,
    bool Esterilizada,
    string Historia,
    string Estado,
    string? FotoUrl,
    string? VideoUrl);
