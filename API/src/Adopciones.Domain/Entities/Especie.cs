namespace Adopciones.Domain.Entities;

// Representa una categoría del catálogo, como Perro, Gato u Otro, con su identificador y nombre.
public sealed class Especie
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();
}
