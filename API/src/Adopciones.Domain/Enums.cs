namespace Adopciones.Domain.Enums;

// Enumera los valores que se pueden registrar para el sexo de una mascota.
public enum Sexo
{
    Macho,
    Hembra
}

// Enumera los tamaños que se pueden asignar a una mascota y usar para filtrar el catálogo.
public enum Tamano
{
    Pequeño,
    Mediano,
    Grande
}

// Enumera los estados de adopción que puede tener una ficha.
public enum EstadoMascota
{
    Disponible,
    Reservada,
    Adoptada
}
