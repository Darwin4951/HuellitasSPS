using Adopciones.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Adopciones.Infrastructure.Persistence;

// Expone las colecciones de mascotas y especies de Entity Framework Core.
// Aplica las configuraciones de las entidades para consultar y guardar datos en SQL Server.
public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Mascota> Mascotas => Set<Mascota>();

    public DbSet<Especie> Especies => Set<Especie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
