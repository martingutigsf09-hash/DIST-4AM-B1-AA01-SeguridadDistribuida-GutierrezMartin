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
    WHERE [MigrationId] = N'20261127154934_InitialCreate'
)
BEGIN
    CREATE TABLE [EnviosCorreo] (
        [Id] uniqueidentifier NOT NULL,
        [Destinatario] nvarchar(256) NOT NULL,
        [Asunto] nvarchar(200) NOT NULL,
        [Estado] nvarchar(30) NOT NULL,
        [CreadoEnUtc] datetime2 NOT NULL,
        [EnviadoEnUtc] datetime2 NULL,
        [Error] nvarchar(max) NULL,
        CONSTRAINT [PK_EnviosCorreo] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127154934_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127154934_InitialCreate', N'11.0.0');
END;

COMMIT;
GO

