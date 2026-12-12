using Adopciones.Application.Interfaces;
using Adopciones.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Adopciones.Application;

// Registra los servicios de mascotas y especies en el contenedor de dependencias.
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMascotaService, MascotaService>();
        services.AddScoped<IEspecieService, EspecieService>();
        return services;
    }
}
