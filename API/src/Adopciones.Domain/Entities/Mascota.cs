using Adopciones.Domain.Enums;
using Adopciones.Domain.Exceptions;

namespace Adopciones.Domain.Entities;

// Representa una mascota del catálogo y protege sus reglas de negocio.
// Valida sus datos y controla qué cambios de estado están permitidos.
public sealed class Mascota
{
    public const int NombreMaxLength = 50;
    public const int RazaMaxLength = 50;
    public const int HistoriaMaxLength = 1500;
    public const int EdadMaxMeses = 300;
    public const string RazaPorDefecto = "Mestizo";

    private Mascota()
    {
    }

    public Mascota(
        string nombre,
        int especieId,
        string? raza,
        int edadMeses,
        Sexo sexo,
        Tamano tamano,
        bool vacunada,
        bool esterilizada,
        string historia)
    {
        Nombre = ValidarObligatorio(nombre, nameof(Nombre), NombreMaxLength);
        EspecieId = ValidarEspecieId(especieId);
        Raza = ValidarOpcional(raza, nameof(Raza), RazaMaxLength, RazaPorDefecto);
        EdadMeses = ValidarEdad(edadMeses);

        if (!Enum.IsDefined(sexo))
        {
            throw new ArgumentOutOfRangeException(nameof(sexo), "El sexo no es válido.");
        }

        if (!Enum.IsDefined(tamano))
        {
            throw new ArgumentOutOfRangeException(nameof(tamano), "El tamaño no es válido.");
        }

        Sexo = sexo;
        Tamano = tamano;
        Vacunada = vacunada;
        Esterilizada = esterilizada;
        Historia = ValidarObligatorio(historia, nameof(Historia), HistoriaMaxLength);
        Estado = EstadoMascota.Disponible;
    }

    public int Id { get; private set; }

    public string Nombre { get; private set; } = null!;

    public int EspecieId { get; private set; }

    public Especie? Especie { get; set; }

    public string Raza { get; private set; } = RazaPorDefecto;

    public int EdadMeses { get; private set; }

    public Sexo Sexo { get; private set; }

    public Tamano Tamano { get; private set; }

    public bool Vacunada { get; private set; }

    public bool Esterilizada { get; private set; }

    public string Historia { get; private set; } = null!;

    public EstadoMascota Estado { get; private set; } = EstadoMascota.Disponible;

    public string? FotoRuta { get; private set; }

    public string? VideoRuta { get; private set; }

    public void Actualizar(
        string nombre,
        int especieId,
        string? raza,
        int edadMeses,
        Sexo sexo,
        Tamano tamano,
        bool vacunada,
        bool esterilizada,
        string historia)
    {
        Nombre = ValidarObligatorio(nombre, nameof(Nombre), NombreMaxLength);
        EspecieId = ValidarEspecieId(especieId);
        Raza = ValidarOpcional(raza, nameof(Raza), RazaMaxLength, RazaPorDefecto);
        EdadMeses = ValidarEdad(edadMeses);

        if (!Enum.IsDefined(sexo))
        {
            throw new ArgumentOutOfRangeException(nameof(sexo), "El sexo no es válido.");
        }

        if (!Enum.IsDefined(tamano))
        {
            throw new ArgumentOutOfRangeException(nameof(tamano), "El tamaño no es válido.");
        }

        Sexo = sexo;
        Tamano = tamano;
        Vacunada = vacunada;
        Esterilizada = esterilizada;
        Historia = ValidarObligatorio(historia, nameof(Historia), HistoriaMaxLength);
    }

    public void CambiarEstado(EstadoMascota nuevoEstado)
    {
        if (!Enum.IsDefined(nuevoEstado))
        {
            throw new ArgumentOutOfRangeException(nameof(nuevoEstado), "El estado no es válido.");
        }

        if (Estado == EstadoMascota.Adoptada && nuevoEstado != EstadoMascota.Adoptada)
        {
            throw new DomainException(
                "Una mascota Adoptada no puede volver a Disponible ni Reservada.");
        }

        Estado = nuevoEstado;
    }

    public void AsignarFoto(string? ruta) => FotoRuta = ruta;

    public void AsignarVideo(string? ruta) => VideoRuta = ruta;

    private static string ValidarObligatorio(string valor, string nombreCampo, int longitudMaxima)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException($"{nombreCampo} es obligatorio.", nombreCampo);
        }

        var recortado = valor.Trim();
        if (recortado.Length > longitudMaxima)
        {
            throw new ArgumentException(
                $"{nombreCampo} no puede superar {longitudMaxima} caracteres.", nombreCampo);
        }

        return recortado;
    }

    private static string ValidarOpcional(
        string? valor,
        string nombreCampo,
        int longitudMaxima,
        string valorPorDefecto)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return valorPorDefecto;
        }

        var recortado = valor.Trim();
        if (recortado.Length > longitudMaxima)
        {
            throw new ArgumentException(
                $"{nombreCampo} no puede superar {longitudMaxima} caracteres.", nombreCampo);
        }

        return recortado;
    }

    private static int ValidarEdad(int edadMeses)
    {
        if (edadMeses is < 0 or > EdadMaxMeses)
        {
            throw new ArgumentOutOfRangeException(
                nameof(edadMeses),
                edadMeses,
                $"EdadMeses debe estar entre 0 y {EdadMaxMeses}.");
        }

        return edadMeses;
    }

    private static int ValidarEspecieId(int especieId)
    {
        if (especieId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(especieId), "EspecieId debe ser mayor a cero.");
        }

        return especieId;
    }
}
