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
GO

CREATE TABLE [Sinav_Etkinlikler] (
    [Id] int NOT NULL IDENTITY,
    [Ad] nvarchar(max) NOT NULL,
    [Tarih] datetime2 NOT NULL,
    [Kontenjan] int NOT NULL,
    CONSTRAINT [PK_Sinav_Etkinlikler] PRIMARY KEY ([Id])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260601102247_İlkKurulum', N'8.0.27');
GO

COMMIT;
GO

