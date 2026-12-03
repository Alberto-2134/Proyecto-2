/* =====================================================================
   Ecosistema Académico - Script de base de datos para SQL Server
   ---------------------------------------------------------------------
   Crea la base EcosistemaAcademicoDB con todas sus tablas, claves e índices.
   Uso: abrir en SQL Server Management Studio (SSMS) o Azure Data Studio
        conectado a tu servidor y ejecutar (F5).

   NOTA: no hace falta ejecutarlo si se usa la aplicación: al arrancar,
   la aplicación crea/actualiza la base sola (migraciones de EF Core) y
   carga el administrador inicial y, en Desarrollo, los datos de ejemplo.
   El script es idempotente: se puede ejecutar varias veces sin error.
   Generado con: dotnet ef migrations script --idempotent
   ===================================================================== */

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF DB_ID(N'EcosistemaAcademicoDB') IS NULL
    CREATE DATABASE [EcosistemaAcademicoDB];
GO

USE [EcosistemaAcademicoDB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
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
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE TABLE [Asignaturas] (
        [Id] int NOT NULL IDENTITY,
        [Codigo] nvarchar(max) NOT NULL,
        [Nombre] nvarchar(max) NOT NULL,
        [Creditos] int NOT NULL,
        [Area] nvarchar(max) NOT NULL,
        [Nivel] int NOT NULL,
        [Descripcion] nvarchar(max) NOT NULL,
        [Estado] bit NOT NULL,
        CONSTRAINT [PK_Asignaturas] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE TABLE [Usuarios] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(max) NOT NULL,
        [Apellido] nvarchar(max) NOT NULL,
        [Correo] nvarchar(max) NOT NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        [Rol] nvarchar(max) NOT NULL,
        [FechaRegistro] datetime2 NOT NULL,
        [Estado] bit NOT NULL,
        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE TABLE [Administradores] (
        [Id] int NOT NULL,
        [Departamento] nvarchar(max) NOT NULL,
        [NivelAcceso] nvarchar(max) NOT NULL,
        [Cargo] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Administradores] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Administradores_Usuarios_Id] FOREIGN KEY ([Id]) REFERENCES [Usuarios] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE TABLE [Estudiantes] (
        [Id] int NOT NULL,
        [Matricula] nvarchar(max) NOT NULL,
        [Carrera] nvarchar(max) NOT NULL,
        [Nivel] int NOT NULL,
        [Promedio] decimal(5,2) NOT NULL,
        [NecesitaIntervencion] bit NOT NULL,
        CONSTRAINT [PK_Estudiantes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Estudiantes_Usuarios_Id] FOREIGN KEY ([Id]) REFERENCES [Usuarios] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE TABLE [Tutores] (
        [Id] int NOT NULL,
        [Especialidad] nvarchar(max) NOT NULL,
        [Disponibilidad] nvarchar(max) NOT NULL,
        [CalificacionPromedio] decimal(5,2) NOT NULL,
        [CapacidadMaxima] int NOT NULL,
        CONSTRAINT [PK_Tutores] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Tutores_Usuarios_Id] FOREIGN KEY ([Id]) REFERENCES [Usuarios] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE TABLE [Repositorios] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(max) NOT NULL,
        [Sede] nvarchar(max) NOT NULL,
        [Ubicacion] nvarchar(max) NOT NULL,
        [Tipo] nvarchar(max) NOT NULL,
        [CapacidadGB] int NOT NULL,
        [Estado] bit NOT NULL,
        [AdministradorId] int NOT NULL,
        CONSTRAINT [PK_Repositorios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Repositorios_Administradores_AdministradorId] FOREIGN KEY ([AdministradorId]) REFERENCES [Administradores] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE TABLE [Diagnosticos] (
        [Id] int NOT NULL IDENTITY,
        [EstudianteId] int NOT NULL,
        [AsignaturaId] int NOT NULL,
        [NivelRiesgo] nvarchar(max) NOT NULL,
        [Fortalezas] nvarchar(max) NOT NULL,
        [Debilidades] nvarchar(max) NOT NULL,
        [Fecha] datetime2 NOT NULL,
        [Observaciones] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Diagnosticos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Diagnosticos_Asignaturas_AsignaturaId] FOREIGN KEY ([AsignaturaId]) REFERENCES [Asignaturas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Diagnosticos_Estudiantes_EstudianteId] FOREIGN KEY ([EstudianteId]) REFERENCES [Estudiantes] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE TABLE [Emparejamientos] (
        [Id] int NOT NULL IDENTITY,
        [EstudianteId] int NOT NULL,
        [TutorId] int NOT NULL,
        [AsignaturaId] int NOT NULL,
        [PuntajeAfinidad] float NOT NULL,
        [Fecha] datetime2 NOT NULL,
        [Estado] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Emparejamientos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Emparejamientos_Asignaturas_AsignaturaId] FOREIGN KEY ([AsignaturaId]) REFERENCES [Asignaturas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Emparejamientos_Estudiantes_EstudianteId] FOREIGN KEY ([EstudianteId]) REFERENCES [Estudiantes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Emparejamientos_Tutores_TutorId] FOREIGN KEY ([TutorId]) REFERENCES [Tutores] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE TABLE [TutorAsignaturas] (
        [Id] int NOT NULL IDENTITY,
        [TutorId] int NOT NULL,
        [AsignaturaId] int NOT NULL,
        [NivelDominio] nvarchar(max) NOT NULL,
        [AniosExperiencia] int NOT NULL,
        [FechaAsignacion] datetime2 NOT NULL,
        [Estado] bit NOT NULL,
        CONSTRAINT [PK_TutorAsignaturas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TutorAsignaturas_Asignaturas_AsignaturaId] FOREIGN KEY ([AsignaturaId]) REFERENCES [Asignaturas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TutorAsignaturas_Tutores_TutorId] FOREIGN KEY ([TutorId]) REFERENCES [Tutores] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE TABLE [Recursos] (
        [Id] int NOT NULL IDENTITY,
        [Titulo] nvarchar(max) NOT NULL,
        [Tipo] nvarchar(max) NOT NULL,
        [AsignaturaId] int NOT NULL,
        [RepositorioId] int NOT NULL,
        [TutorId] int NOT NULL,
        [UrlRuta] nvarchar(max) NOT NULL,
        [FechaSubida] datetime2 NOT NULL,
        [Estado] bit NOT NULL,
        CONSTRAINT [PK_Recursos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Recursos_Asignaturas_AsignaturaId] FOREIGN KEY ([AsignaturaId]) REFERENCES [Asignaturas] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Recursos_Repositorios_RepositorioId] FOREIGN KEY ([RepositorioId]) REFERENCES [Repositorios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Recursos_Tutores_TutorId] FOREIGN KEY ([TutorId]) REFERENCES [Tutores] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE TABLE [Seguimientos] (
        [Id] int NOT NULL IDENTITY,
        [EmparejamientoId] int NOT NULL,
        [Fecha] datetime2 NOT NULL,
        [Progreso] int NOT NULL,
        [CalificacionAntes] decimal(5,2) NOT NULL,
        [CalificacionDespues] decimal(5,2) NOT NULL,
        [Observaciones] nvarchar(max) NOT NULL,
        [ProximaSesion] datetime2 NULL,
        CONSTRAINT [PK_Seguimientos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Seguimientos_Emparejamientos_EmparejamientoId] FOREIGN KEY ([EmparejamientoId]) REFERENCES [Emparejamientos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE INDEX [IX_Diagnosticos_AsignaturaId] ON [Diagnosticos] ([AsignaturaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE INDEX [IX_Diagnosticos_EstudianteId] ON [Diagnosticos] ([EstudianteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE INDEX [IX_Emparejamientos_AsignaturaId] ON [Emparejamientos] ([AsignaturaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE INDEX [IX_Emparejamientos_EstudianteId] ON [Emparejamientos] ([EstudianteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE INDEX [IX_Emparejamientos_TutorId] ON [Emparejamientos] ([TutorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE INDEX [IX_Recursos_AsignaturaId] ON [Recursos] ([AsignaturaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE INDEX [IX_Recursos_RepositorioId] ON [Recursos] ([RepositorioId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE INDEX [IX_Recursos_TutorId] ON [Recursos] ([TutorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE INDEX [IX_Repositorios_AdministradorId] ON [Repositorios] ([AdministradorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE INDEX [IX_Seguimientos_EmparejamientoId] ON [Seguimientos] ([EmparejamientoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE INDEX [IX_TutorAsignaturas_AsignaturaId] ON [TutorAsignaturas] ([AsignaturaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    CREATE INDEX [IX_TutorAsignaturas_TutorId] ON [TutorAsignaturas] ([TutorId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111014419_Inicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261111014419_Inicial', N'10.0.15');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN

                    UPDATE [Usuarios] SET [Rol] = LEFT([Rol], 20) WHERE LEN([Rol]) > 20;
                    UPDATE [Usuarios] SET [PasswordHash] = LEFT([PasswordHash], 100) WHERE LEN([PasswordHash]) > 100;
                    UPDATE [Usuarios] SET [Nombre] = LEFT([Nombre], 50) WHERE LEN([Nombre]) > 50;
                    UPDATE [Usuarios] SET [Correo] = LEFT([Correo], 100) WHERE LEN([Correo]) > 100;
                    UPDATE [Usuarios] SET [Apellido] = LEFT([Apellido], 50) WHERE LEN([Apellido]) > 50;
                    UPDATE [Tutores] SET [Especialidad] = LEFT([Especialidad], 60) WHERE LEN([Especialidad]) > 60;
                    UPDATE [Tutores] SET [Disponibilidad] = LEFT([Disponibilidad], 100) WHERE LEN([Disponibilidad]) > 100;
                    UPDATE [TutorAsignaturas] SET [NivelDominio] = LEFT([NivelDominio], 20) WHERE LEN([NivelDominio]) > 20;
                    UPDATE [Seguimientos] SET [Observaciones] = LEFT([Observaciones], 500) WHERE LEN([Observaciones]) > 500;
                    UPDATE [Repositorios] SET [Ubicacion] = LEFT([Ubicacion], 100) WHERE LEN([Ubicacion]) > 100;
                    UPDATE [Repositorios] SET [Tipo] = LEFT([Tipo], 20) WHERE LEN([Tipo]) > 20;
                    UPDATE [Repositorios] SET [Sede] = LEFT([Sede], 60) WHERE LEN([Sede]) > 60;
                    UPDATE [Repositorios] SET [Nombre] = LEFT([Nombre], 100) WHERE LEN([Nombre]) > 100;
                    UPDATE [Recursos] SET [UrlRuta] = LEFT([UrlRuta], 300) WHERE LEN([UrlRuta]) > 300;
                    UPDATE [Recursos] SET [Titulo] = LEFT([Titulo], 150) WHERE LEN([Titulo]) > 150;
                    UPDATE [Recursos] SET [Tipo] = LEFT([Tipo], 20) WHERE LEN([Tipo]) > 20;
                    UPDATE [Estudiantes] SET [Matricula] = LEFT([Matricula], 9) WHERE LEN([Matricula]) > 9;
                    UPDATE [Estudiantes] SET [Carrera] = LEFT([Carrera], 60) WHERE LEN([Carrera]) > 60;
                    UPDATE [Emparejamientos] SET [Estado] = LEFT([Estado], 20) WHERE LEN([Estado]) > 20;
                    UPDATE [Diagnosticos] SET [Observaciones] = LEFT([Observaciones], 500) WHERE LEN([Observaciones]) > 500;
                    UPDATE [Diagnosticos] SET [NivelRiesgo] = LEFT([NivelRiesgo], 10) WHERE LEN([NivelRiesgo]) > 10;
                    UPDATE [Diagnosticos] SET [Fortalezas] = LEFT([Fortalezas], 500) WHERE LEN([Fortalezas]) > 500;
                    UPDATE [Diagnosticos] SET [Debilidades] = LEFT([Debilidades], 500) WHERE LEN([Debilidades]) > 500;
                    UPDATE [Asignaturas] SET [Nombre] = LEFT([Nombre], 100) WHERE LEN([Nombre]) > 100;
                    UPDATE [Asignaturas] SET [Descripcion] = LEFT([Descripcion], 500) WHERE LEN([Descripcion]) > 500;
                    UPDATE [Asignaturas] SET [Codigo] = LEFT([Codigo], 7) WHERE LEN([Codigo]) > 7;
                    UPDATE [Asignaturas] SET [Area] = LEFT([Area], 60) WHERE LEN([Area]) > 60;
                    UPDATE [Administradores] SET [NivelAcceso] = LEFT([NivelAcceso], 20) WHERE LEN([NivelAcceso]) > 20;
                    UPDATE [Administradores] SET [Departamento] = LEFT([Departamento], 60) WHERE LEN([Departamento]) > 60;
                    UPDATE [Administradores] SET [Cargo] = LEFT([Cargo], 60) WHERE LEN([Cargo]) > 60;
                
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN

                    UPDATE u SET Correo = LEFT(CONCAT('duplicado', u.Id, '.', u.Correo), 100)
                    FROM [Usuarios] u
                    WHERE EXISTS (SELECT 1 FROM [Usuarios] o WHERE o.Correo = u.Correo AND o.Id < u.Id);
                
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN

                    UPDATE e SET Matricula = 'X' + RIGHT('00000000' + CAST(e.Id AS varchar(10)), 8)
                    FROM [Estudiantes] e
                    WHERE EXISTS (SELECT 1 FROM [Estudiantes] o WHERE o.Matricula = e.Matricula AND o.Id < e.Id);
                
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN

                    UPDATE a SET Codigo = 'X' + RIGHT('000000' + CAST(a.Id AS varchar(10)), 6)
                    FROM [Asignaturas] a
                    WHERE EXISTS (SELECT 1 FROM [Asignaturas] o WHERE o.Codigo = a.Codigo AND o.Id < a.Id);
                
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN

                    DELETE t FROM [TutorAsignaturas] t
                    WHERE EXISTS (SELECT 1 FROM [TutorAsignaturas] o
                                  WHERE o.TutorId = t.TutorId AND o.AsignaturaId = t.AsignaturaId AND o.Id < t.Id);
                
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DROP INDEX [IX_TutorAsignaturas_TutorId] ON [TutorAsignaturas];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var nvarchar(max);
    SELECT @var = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Usuarios]') AND [c].[name] = N'Rol');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [Usuarios] DROP CONSTRAINT ' + @var + ';');
    ALTER TABLE [Usuarios] ALTER COLUMN [Rol] nvarchar(20) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var1 nvarchar(max);
    SELECT @var1 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Usuarios]') AND [c].[name] = N'PasswordHash');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Usuarios] DROP CONSTRAINT ' + @var1 + ';');
    ALTER TABLE [Usuarios] ALTER COLUMN [PasswordHash] nvarchar(100) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var2 nvarchar(max);
    SELECT @var2 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Usuarios]') AND [c].[name] = N'Nombre');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Usuarios] DROP CONSTRAINT ' + @var2 + ';');
    ALTER TABLE [Usuarios] ALTER COLUMN [Nombre] nvarchar(50) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var3 nvarchar(max);
    SELECT @var3 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Usuarios]') AND [c].[name] = N'Correo');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Usuarios] DROP CONSTRAINT ' + @var3 + ';');
    ALTER TABLE [Usuarios] ALTER COLUMN [Correo] nvarchar(100) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var4 nvarchar(max);
    SELECT @var4 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Usuarios]') AND [c].[name] = N'Apellido');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Usuarios] DROP CONSTRAINT ' + @var4 + ';');
    ALTER TABLE [Usuarios] ALTER COLUMN [Apellido] nvarchar(50) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var5 nvarchar(max);
    SELECT @var5 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Tutores]') AND [c].[name] = N'Especialidad');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Tutores] DROP CONSTRAINT ' + @var5 + ';');
    ALTER TABLE [Tutores] ALTER COLUMN [Especialidad] nvarchar(60) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var6 nvarchar(max);
    SELECT @var6 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Tutores]') AND [c].[name] = N'Disponibilidad');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [Tutores] DROP CONSTRAINT ' + @var6 + ';');
    ALTER TABLE [Tutores] ALTER COLUMN [Disponibilidad] nvarchar(100) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var7 nvarchar(max);
    SELECT @var7 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TutorAsignaturas]') AND [c].[name] = N'NivelDominio');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [TutorAsignaturas] DROP CONSTRAINT ' + @var7 + ';');
    ALTER TABLE [TutorAsignaturas] ALTER COLUMN [NivelDominio] nvarchar(20) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var8 nvarchar(max);
    SELECT @var8 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Seguimientos]') AND [c].[name] = N'Observaciones');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [Seguimientos] DROP CONSTRAINT ' + @var8 + ';');
    ALTER TABLE [Seguimientos] ALTER COLUMN [Observaciones] nvarchar(500) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var9 nvarchar(max);
    SELECT @var9 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Repositorios]') AND [c].[name] = N'Ubicacion');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [Repositorios] DROP CONSTRAINT ' + @var9 + ';');
    ALTER TABLE [Repositorios] ALTER COLUMN [Ubicacion] nvarchar(100) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var10 nvarchar(max);
    SELECT @var10 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Repositorios]') AND [c].[name] = N'Tipo');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [Repositorios] DROP CONSTRAINT ' + @var10 + ';');
    ALTER TABLE [Repositorios] ALTER COLUMN [Tipo] nvarchar(20) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var11 nvarchar(max);
    SELECT @var11 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Repositorios]') AND [c].[name] = N'Sede');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [Repositorios] DROP CONSTRAINT ' + @var11 + ';');
    ALTER TABLE [Repositorios] ALTER COLUMN [Sede] nvarchar(60) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var12 nvarchar(max);
    SELECT @var12 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Repositorios]') AND [c].[name] = N'Nombre');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [Repositorios] DROP CONSTRAINT ' + @var12 + ';');
    ALTER TABLE [Repositorios] ALTER COLUMN [Nombre] nvarchar(100) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var13 nvarchar(max);
    SELECT @var13 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Recursos]') AND [c].[name] = N'UrlRuta');
    IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [Recursos] DROP CONSTRAINT ' + @var13 + ';');
    ALTER TABLE [Recursos] ALTER COLUMN [UrlRuta] nvarchar(300) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var14 nvarchar(max);
    SELECT @var14 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Recursos]') AND [c].[name] = N'Titulo');
    IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [Recursos] DROP CONSTRAINT ' + @var14 + ';');
    ALTER TABLE [Recursos] ALTER COLUMN [Titulo] nvarchar(150) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var15 nvarchar(max);
    SELECT @var15 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Recursos]') AND [c].[name] = N'Tipo');
    IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [Recursos] DROP CONSTRAINT ' + @var15 + ';');
    ALTER TABLE [Recursos] ALTER COLUMN [Tipo] nvarchar(20) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var16 nvarchar(max);
    SELECT @var16 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Estudiantes]') AND [c].[name] = N'Matricula');
    IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [Estudiantes] DROP CONSTRAINT ' + @var16 + ';');
    ALTER TABLE [Estudiantes] ALTER COLUMN [Matricula] nvarchar(9) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var17 nvarchar(max);
    SELECT @var17 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Estudiantes]') AND [c].[name] = N'Carrera');
    IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [Estudiantes] DROP CONSTRAINT ' + @var17 + ';');
    ALTER TABLE [Estudiantes] ALTER COLUMN [Carrera] nvarchar(60) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var18 nvarchar(max);
    SELECT @var18 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Emparejamientos]') AND [c].[name] = N'Estado');
    IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [Emparejamientos] DROP CONSTRAINT ' + @var18 + ';');
    ALTER TABLE [Emparejamientos] ALTER COLUMN [Estado] nvarchar(20) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var19 nvarchar(max);
    SELECT @var19 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Diagnosticos]') AND [c].[name] = N'Observaciones');
    IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [Diagnosticos] DROP CONSTRAINT ' + @var19 + ';');
    ALTER TABLE [Diagnosticos] ALTER COLUMN [Observaciones] nvarchar(500) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var20 nvarchar(max);
    SELECT @var20 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Diagnosticos]') AND [c].[name] = N'NivelRiesgo');
    IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [Diagnosticos] DROP CONSTRAINT ' + @var20 + ';');
    ALTER TABLE [Diagnosticos] ALTER COLUMN [NivelRiesgo] nvarchar(10) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var21 nvarchar(max);
    SELECT @var21 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Diagnosticos]') AND [c].[name] = N'Fortalezas');
    IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [Diagnosticos] DROP CONSTRAINT ' + @var21 + ';');
    ALTER TABLE [Diagnosticos] ALTER COLUMN [Fortalezas] nvarchar(500) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var22 nvarchar(max);
    SELECT @var22 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Diagnosticos]') AND [c].[name] = N'Debilidades');
    IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [Diagnosticos] DROP CONSTRAINT ' + @var22 + ';');
    ALTER TABLE [Diagnosticos] ALTER COLUMN [Debilidades] nvarchar(500) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var23 nvarchar(max);
    SELECT @var23 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Asignaturas]') AND [c].[name] = N'Nombre');
    IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [Asignaturas] DROP CONSTRAINT ' + @var23 + ';');
    ALTER TABLE [Asignaturas] ALTER COLUMN [Nombre] nvarchar(100) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var24 nvarchar(max);
    SELECT @var24 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Asignaturas]') AND [c].[name] = N'Descripcion');
    IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [Asignaturas] DROP CONSTRAINT ' + @var24 + ';');
    ALTER TABLE [Asignaturas] ALTER COLUMN [Descripcion] nvarchar(500) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var25 nvarchar(max);
    SELECT @var25 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Asignaturas]') AND [c].[name] = N'Codigo');
    IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [Asignaturas] DROP CONSTRAINT ' + @var25 + ';');
    ALTER TABLE [Asignaturas] ALTER COLUMN [Codigo] nvarchar(7) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var26 nvarchar(max);
    SELECT @var26 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Asignaturas]') AND [c].[name] = N'Area');
    IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [Asignaturas] DROP CONSTRAINT ' + @var26 + ';');
    ALTER TABLE [Asignaturas] ALTER COLUMN [Area] nvarchar(60) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var27 nvarchar(max);
    SELECT @var27 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Administradores]') AND [c].[name] = N'NivelAcceso');
    IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [Administradores] DROP CONSTRAINT ' + @var27 + ';');
    ALTER TABLE [Administradores] ALTER COLUMN [NivelAcceso] nvarchar(20) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var28 nvarchar(max);
    SELECT @var28 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Administradores]') AND [c].[name] = N'Departamento');
    IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [Administradores] DROP CONSTRAINT ' + @var28 + ';');
    ALTER TABLE [Administradores] ALTER COLUMN [Departamento] nvarchar(60) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    DECLARE @var29 nvarchar(max);
    SELECT @var29 = QUOTENAME([d].[name])
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Administradores]') AND [c].[name] = N'Cargo');
    IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [Administradores] DROP CONSTRAINT ' + @var29 + ';');
    ALTER TABLE [Administradores] ALTER COLUMN [Cargo] nvarchar(60) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuarios_Correo] ON [Usuarios] ([Correo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    CREATE UNIQUE INDEX [IX_TutorAsignaturas_TutorId_AsignaturaId] ON [TutorAsignaturas] ([TutorId], [AsignaturaId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Estudiantes_Matricula] ON [Estudiantes] ([Matricula]) WHERE [Matricula] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Asignaturas_Codigo] ON [Asignaturas] ([Codigo]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201012935_ValidacionesYMejoras'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261201012935_ValidacionesYMejoras', N'10.0.15');
END;

COMMIT;
GO

