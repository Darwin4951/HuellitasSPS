using Adopciones.Domain.Entities;
using Adopciones.Domain.Enums;
using Adopciones.Domain.Exceptions;

namespace Adopciones.Application.Tests.Domain;

// Pruebas de las reglas de negocio de la entidad Mascota:
// estado inicial, transiciones de estado permitidas y rango de edad.
public sealed class MascotaReglasTests
{
    private static Mascota CrearMascota(int edadMeses = 12) =>
        new(
            "Luna",
            1,
            "Mestizo",
            edadMeses,
            Sexo.Hembra,
            Tamano.Mediano,
            vacunada: true,
            esterilizada: false,
            "Rescatada en el sector norte.");

    [Fact]
    public void NuevaMascota_EstadoInicial_DebeSerDisponible()
    {
        var mascota = CrearMascota();

        Assert.Equal(EstadoMascota.Disponible, mascota.Estado);
    }

    [Fact]
    public void CambiarEstado_DesdeDisponibleAAdoptada_PermiteElCambio()
    {
        var mascota = CrearMascota();

        mascota.CambiarEstado(EstadoMascota.Adoptada);

        Assert.Equal(EstadoMascota.Adoptada, mascota.Estado);
    }

    [Fact]
    public void MascotaAdoptada_NoPuedeVolverADisponible()
    {
        var mascota = CrearMascota();
        mascota.CambiarEstado(EstadoMascota.Adoptada);

        var excepcion = Assert.Throws<DomainException>(
            () => mascota.CambiarEstado(EstadoMascota.Disponible));

        Assert.Contains("adoptada", excepcion.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(EstadoMascota.Adoptada, mascota.Estado);
    }

    [Fact]
    public void MascotaAdoptada_NoPuedeVolverAReservada()
    {
        var mascota = CrearMascota();
        mascota.CambiarEstado(EstadoMascota.Adoptada);

        var excepcion = Assert.Throws<DomainException>(
            () => mascota.CambiarEstado(EstadoMascota.Reservada));

        Assert.Contains("adoptada", excepcion.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(EstadoMascota.Adoptada, mascota.Estado);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(301)]
    public void EdadMeses_FueraDeRango_LanzaArgumentOutOfRangeException(int edadMeses)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CrearMascota(edadMeses));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(300)]
    public void EdadMeses_EnLimitesPermitidos_CreaLaMascota(int edadMeses)
    {
        var mascota = CrearMascota(edadMeses);

        Assert.Equal(edadMeses, mascota.EdadMeses);
        Assert.Equal(EstadoMascota.Disponible, mascota.Estado);
    }
}
