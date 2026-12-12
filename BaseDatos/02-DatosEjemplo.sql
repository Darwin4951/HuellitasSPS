-- ============================================================================
-- Huellitas SPS - Datos de ejemplo
-- Inserta las mascotas registradas durante las pruebas del proyecto.
-- Ejecutar DESPUES de 01-CrearEstructura.sql (o de la migracion de EF Core).
-- Las especies Perro, Gato y Otro ya las carga la estructura.
-- ============================================================================
USE HuellitasSPS;
GO

IF NOT EXISTS (SELECT 1 FROM Mascotas)
BEGIN
    SET IDENTITY_INSERT Mascotas ON;

    INSERT INTO Mascotas (Id, Nombre, EspecieId, Raza, EdadMeses, Sexo, Tamano, Vacunada, Esterilizada, Historia, Estado)
    VALUES
    (1, N'Oso', 1, N'mestizo', 14, N'Macho', N'Pequeño', 1, 1, N'Oso es un perro que no le gusta estar en casa a el solo le gsta pasar en la calle', N'Disponible'),
    (3, N'Pequena', 1, N'mestizo', 24, N'Hembra', N'Pequeño', 1, 1, N'Mascota se le ecapa siempre a los vecinos.', N'Disponible'),
    (4, N'Cirax', 1, N'chihuahua', 48, N'Hembra', N'Pequeño', 1, 1, N'Duenos no pueden pagarle la comida.', N'Disponible'),
    (6, N'Misinga', 1, N'Aguacatero', 64, N'Hembra', N'Pequeño', 1, 1, N'Estaba tirada en l acalle y lo rescatamos.', N'Disponible');

    SET IDENTITY_INSERT Mascotas OFF;
END;
GO