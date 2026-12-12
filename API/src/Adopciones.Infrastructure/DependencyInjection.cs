using Adopciones.Application.Interfaces;
using Adopciones.Infrastructure.Persistence;
using Adopciones.Infrastructure.Repositories;
using Adopciones.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Adopciones.Infrastructure;

// Configura Entity Framework Core para SQL Server y registra los repositorios y el almacenamiento local.
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        string webRootPath)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IMascotaRepository, MascotaRepository>();
        services.AddScoped<IEspecieRepository, EspecieRepository>();
        services.AddSingleton<IFileStorage>(new FileStorage(webRootPath));

        return services;
    }
}
