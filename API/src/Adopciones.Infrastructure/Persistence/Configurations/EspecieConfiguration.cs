using Adopciones.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adopciones.Infrastructure.Persistence.Configurations;

// Mapea Especie a su tabla, exige nombres únicos y define las especies iniciales del catálogo.
internal sealed class EspecieConfiguration : IEntityTypeConfiguration<Especie>
{
    public void Configure(EntityTypeBuilder<Especie> builder)
    {
        builder.ToTable("Especies");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(e => e.Nombre)
            .IsUnique()
            .HasDatabaseName("UX_Especies_Nombre");

        builder.HasData(
            new Especie { Id = 1, Nombre = "Perro" },
            new Especie { Id = 2, Nombre = "Gato" },
            new Especie { Id = 3, Nombre = "Otro" });
    }
}
