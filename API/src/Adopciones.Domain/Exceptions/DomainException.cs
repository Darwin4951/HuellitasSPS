namespace Adopciones.Domain.Exceptions;

// Indica que una operación infringió una regla de negocio del dominio.
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
