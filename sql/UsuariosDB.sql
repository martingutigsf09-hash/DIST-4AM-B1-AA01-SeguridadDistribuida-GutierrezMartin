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
    WHERE [MigrationId] = N'20261127154931_InitialCreate'
)
BEGIN
    CREATE TABLE [Perfiles] (
        [UsuarioId] uniqueidentifier NOT NULL,
        [Nombre] nvarchar(120) NOT NULL,
        [Correo] nvarchar(256) NOT NULL,
        [CreadoEnUtc] datetime2 NOT NULL,
        [ActualizadoEnUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_Perfiles] PRIMARY KEY ([UsuarioId])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127154931_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Perfiles_Correo] ON [Perfiles] ([Correo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127154931_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127154931_InitialCreate', N'11.0.0');
END;

COMMIT;
GO

