using Adopciones.Domain.Entities;
using Adopciones.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Adopciones.Infrastructure.Persistence.Configurations;

// Mapea la entidad Mascota a su tabla, sus columnas y sus restricciones.
// Configura su relación con Especie mediante la clave foránea EspecieId.
internal sealed class MascotaConfiguration : IEntityTypeConfiguration<Mascota>
{
    public void Configure(EntityTypeBuilder<Mascota> builder)
    {
        builder.ToTable(tabla =>
        {
            tabla.HasCheckConstraint(
                "CK_Mascotas_EdadMeses",
                "[EdadMeses] >= 0 AND [EdadMeses] <= 300");
        });

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedOnAdd();

        builder.Property(m => m.Nombre)
            .IsRequired()
            .HasMaxLength(Mascota.NombreMaxLength);

        builder.Property(m => m.EspecieId)
            .IsRequired();

        builder.Property(m => m.Raza)
            .IsRequired()
            .HasMaxLength(Mascota.RazaMaxLength)
            .HasDefaultValue(Mascota.RazaPorDefecto);

        builder.Property(m => m.EdadMeses)
            .IsRequired();

        builder.Property(m => m.Sexo)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(m => m.Tamano)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(m => m.Vacunada)
            .IsRequired();

        builder.Property(m => m.Esterilizada)
            .IsRequired();

        builder.Property(m => m.Historia)
            .IsRequired()
            .HasMaxLength(Mascota.HistoriaMaxLength);

        builder.Property(m => m.Estado)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(15)
            .HasDefaultValue(EstadoMascota.Disponible);

        builder.Property(m => m.FotoRuta)
            .HasMaxLength(500);

        builder.Property(m => m.VideoRuta)
            .HasMaxLength(500);

        builder.HasOne(m => m.Especie)
            .WithMany(e => e.Mascotas)
            .HasForeignKey(m => m.EspecieId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
