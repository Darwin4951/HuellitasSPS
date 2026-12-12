using System.ComponentModel.DataAnnotations;
using Adopciones.Application.DTOs;

namespace Adopciones.Application.Tests.Validacion;

// Pruebas de las validaciones de los DTOs (DataAnnotations) que la API
// aplica automáticamente antes de llegar al controlador.
public sealed class DtoValidacionTests
{
    private static CreateMascotaDto CrearDtoValido() => new()
    {
        Nombre = "Luna",
        EspecieId = 1,
        Raza = "Mestizo",
        EdadMeses = 12,
        Sexo = "Hembra",
        Tamano = "Mediano",
        Vacunada = true,
        Esterilizada = false,
        Historia = "Rescatada en el sector norte."
    };

    [Fact]
    public void DtoValido_DebePasarValidacion()
    {
        var dto = CrearDtoValido();
        var resultados = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            resultados,
            validateAllProperties: true);

        Assert.True(valido, string.Join("; ", resultados.Select(r => r.ErrorMessage)));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(301)]
    public void EdadMeses_FueraDeRango_ElDtoNoEsValido(int edadMeses)
    {
        var dto = CrearDtoValido();
        dto.EdadMeses = edadMeses;
        var resultados = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            resultados,
            validateAllProperties: true);

        Assert.False(valido);
        Assert.Contains(
            resultados,
            resultado => resultado.MemberNames.Contains(nameof(CreateMascotaDto.EdadMeses)));
    }

    [Fact]
    public void CambioEstado_ValorNoEnumerado_ElDtoNoEsValido()
    {
        var dto = new ChangeEstadoDto { Estado = "Desaparecida" };
        var resultados = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            resultados,
            validateAllProperties: true);

        Assert.False(valido);
        Assert.Contains(
            resultados,
            resultado => resultado.MemberNames.Contains(nameof(ChangeEstadoDto.Estado)));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("2")]
    public void Tamano_ComoNumero_ElDtoNoEsValido(string tamano)
    {
        var dto = CrearDtoValido();
        dto.Tamano = tamano;
        var resultados = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            resultados,
            validateAllProperties: true);

        Assert.False(valido);
    }

    [Fact]
    public void Vacunada_NoEnviada_ElDtoNoEsValido()
    {
        var dto = CrearDtoValido();
        dto.Vacunada = null;
        var resultados = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            resultados,
            validateAllProperties: true);

        Assert.False(valido);
    }

    [Fact]
    public void Consulta_PaginaFueraDeLimite_NoEsValida()
    {
        var consulta = new MascotaQuery { Page = int.MaxValue };
        var resultados = new List<ValidationResult>();

        var valido = Validator.TryValidateObject(
            consulta,
            new ValidationContext(consulta),
            resultados,
            validateAllProperties: true);

        Assert.False(valido);
    }
}
