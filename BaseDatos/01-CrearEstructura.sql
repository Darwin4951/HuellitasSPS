-- ============================================================================
-- Huellitas SPS - Estructura de la base de datos
-- Crea la base HuellitasSPS, las tablas Especies y Mascotas y carga las especies.
-- Equivale a la migracion InitialCreate de EF Core: usa este script O 1-ConfigurarBD.bat.
-- ============================================================================
IF DB_ID(N'HuellitasSPS') IS NULL
    CREATE DATABASE HuellitasSPS;
GO

USE HuellitasSPS;
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121024255_InitialCreate'
)
BEGIN
    CREATE TABLE [Especies] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(50) NOT NULL,
        CONSTRAINT [PK_Especies] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121024255_InitialCreate'
)
BEGIN
    CREATE TABLE [Mascotas] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(50) NOT NULL,
        [EspecieId] int NOT NULL,
        [Raza] nvarchar(50) NOT NULL DEFAULT N'Mestizo',
        [EdadMeses] int NOT NULL,
        [Sexo] nvarchar(10) NOT NULL,
        [Tamano] nvarchar(10) NOT NULL,
        [Vacunada] bit NOT NULL,
        [Esterilizada] bit NOT NULL,
        [Historia] nvarchar(1500) NOT NULL,
        [Estado] nvarchar(15) NOT NULL DEFAULT N'Disponible',
        [FotoRuta] nvarchar(500) NULL,
        [VideoRuta] nvarchar(500) NULL,
        CONSTRAINT [PK_Mascotas] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Mascotas_EdadMeses] CHECK ([EdadMeses] >= 0 AND [EdadMeses] <= 300),
        CONSTRAINT [FK_Mascotas_Especies_EspecieId] FOREIGN KEY ([EspecieId]) REFERENCES [Especies] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121024255_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Nombre') AND [object_id] = OBJECT_ID(N'[Especies]'))
        SET IDENTITY_INSERT [Especies] ON;
    EXEC(N'INSERT INTO [Especies] ([Id], [Nombre])
    VALUES (1, N''Perro''),
    (2, N''Gato''),
    (3, N''Otro'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Nombre') AND [object_id] = OBJECT_ID(N'[Especies]'))
        SET IDENTITY_INSERT [Especies] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121024255_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [UX_Especies_Nombre] ON [Especies] ([Nombre]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121024255_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Mascotas_EspecieId] ON [Mascotas] ([EspecieId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121024255_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261121024255_InitialCreate', N'10.0.15');
END;

COMMIT;
GO

