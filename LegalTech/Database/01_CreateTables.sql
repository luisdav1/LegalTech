/* ============================================================
   LegalTech - Sistema de gestion legal
   Script de creacion de tablas (SQL Server Express)
   Ejecutar sobre la base de datos LegalTech.
   ============================================================ */
USE [LegalTech];
GO

SET NOCOUNT ON;
GO

/* ---------- Admin ---------- */
IF OBJECT_ID('dbo.Admin', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Admin
    (
        Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Admin PRIMARY KEY,
        Nombres         NVARCHAR(100) NOT NULL,
        Apellidos       NVARCHAR(100) NOT NULL,
        Identificacion  NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Admin_Identificacion UNIQUE,
        Email           NVARCHAR(150) NOT NULL CONSTRAINT UQ_Admin_Email UNIQUE,
        Telefono        NVARCHAR(20)  NULL,
        Direccion       NVARCHAR(200) NULL,
        FechaNacimiento DATE          NULL,
        NombreUsuario   NVARCHAR(50)  NOT NULL CONSTRAINT UQ_Admin_NombreUsuario UNIQUE,
        ContrasenaHash  NVARCHAR(256) NOT NULL,
        UltimoAcceso    DATETIME2     NULL,
        Activo          BIT           NOT NULL CONSTRAINT DF_Admin_Activo DEFAULT(1),
        FechaRegistro   DATETIME2     NOT NULL CONSTRAINT DF_Admin_FechaRegistro DEFAULT(SYSDATETIME())
    );
END
GO

/* ---------- Abogado ---------- */
IF OBJECT_ID('dbo.Abogado', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Abogado
    (
        Id               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Abogado PRIMARY KEY,
        Nombres          NVARCHAR(100) NOT NULL,
        Apellidos        NVARCHAR(100) NOT NULL,
        Identificacion   NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Abogado_Identificacion UNIQUE,
        Email            NVARCHAR(150) NOT NULL CONSTRAINT UQ_Abogado_Email UNIQUE,
        Telefono         NVARCHAR(20)  NULL,
        Direccion        NVARCHAR(200) NULL,
        FechaNacimiento  DATE          NULL,
        NumeroColegiado  NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Abogado_NumeroColegiado UNIQUE,
        Especialidad     NVARCHAR(100) NULL,
        AniosExperiencia INT           NULL,
        Activo           BIT           NOT NULL CONSTRAINT DF_Abogado_Activo DEFAULT(1),
        FechaRegistro    DATETIME2     NOT NULL CONSTRAINT DF_Abogado_FechaRegistro DEFAULT(SYSDATETIME())
    );
END
GO

/* ---------- Cliente ---------- */
IF OBJECT_ID('dbo.Cliente', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Cliente
    (
        Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cliente PRIMARY KEY,
        Nombres         NVARCHAR(100) NOT NULL,
        Apellidos       NVARCHAR(100) NOT NULL,
        Identificacion  NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Cliente_Identificacion UNIQUE,
        Email           NVARCHAR(150) NOT NULL CONSTRAINT UQ_Cliente_Email UNIQUE,
        Telefono        NVARCHAR(20)  NULL,
        Direccion       NVARCHAR(200) NULL,
        FechaNacimiento DATE          NULL,
        TipoCliente     NVARCHAR(20)  NOT NULL,
        RazonSocial     NVARCHAR(150) NULL,
        Ocupacion       NVARCHAR(100) NULL,
        Activo          BIT           NOT NULL CONSTRAINT DF_Cliente_Activo DEFAULT(1),
        FechaRegistro   DATETIME2     NOT NULL CONSTRAINT DF_Cliente_FechaRegistro DEFAULT(SYSDATETIME())
    );
END
GO

/* ---------- Juez ---------- */
IF OBJECT_ID('dbo.Juez', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Juez
    (
        Id                INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Juez PRIMARY KEY,
        Nombres           NVARCHAR(100) NOT NULL,
        Apellidos         NVARCHAR(100) NOT NULL,
        Identificacion    NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Juez_Identificacion UNIQUE,
        Email             NVARCHAR(150) NOT NULL CONSTRAINT UQ_Juez_Email UNIQUE,
        Telefono          NVARCHAR(20)  NULL,
        Direccion         NVARCHAR(200) NULL,
        FechaNacimiento   DATE          NULL,
        MatriculaJudicial NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Juez_MatriculaJudicial UNIQUE,
        Juzgado           NVARCHAR(150) NULL,
        Categoria         NVARCHAR(80)  NULL,
        Especialidad      NVARCHAR(100) NULL,
        Activo            BIT           NOT NULL CONSTRAINT DF_Juez_Activo DEFAULT(1),
        FechaRegistro     DATETIME2     NOT NULL CONSTRAINT DF_Juez_FechaRegistro DEFAULT(SYSDATETIME())
    );
END
GO

/* ---------- Secretario ---------- */
IF OBJECT_ID('dbo.Secretario', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Secretario
    (
        Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Secretario PRIMARY KEY,
        Nombres         NVARCHAR(100) NOT NULL,
        Apellidos       NVARCHAR(100) NOT NULL,
        Identificacion  NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Secretario_Identificacion UNIQUE,
        Email           NVARCHAR(150) NOT NULL CONSTRAINT UQ_Secretario_Email UNIQUE,
        Telefono        NVARCHAR(20)  NULL,
        Direccion       NVARCHAR(200) NULL,
        FechaNacimiento DATE          NULL,
        NumeroEmpleado  NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Secretario_NumeroEmpleado UNIQUE,
        Departamento    NVARCHAR(100) NULL,
        Activo          BIT           NOT NULL CONSTRAINT DF_Secretario_Activo DEFAULT(1),
        FechaRegistro   DATETIME2     NOT NULL CONSTRAINT DF_Secretario_FechaRegistro DEFAULT(SYSDATETIME())
    );
END
GO

/* ---------- Investigador ---------- */
IF OBJECT_ID('dbo.Investigador', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Investigador
    (
        Id                  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Investigador PRIMARY KEY,
        Nombres             NVARCHAR(100) NOT NULL,
        Apellidos           NVARCHAR(100) NOT NULL,
        Identificacion      NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Investigador_Identificacion UNIQUE,
        Email               NVARCHAR(150) NOT NULL CONSTRAINT UQ_Investigador_Email UNIQUE,
        Telefono            NVARCHAR(20)  NULL,
        Direccion           NVARCHAR(200) NULL,
        FechaNacimiento     DATE          NULL,
        NumeroLicencia      NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Investigador_NumeroLicencia UNIQUE,
        AreaEspecializacion NVARCHAR(100) NULL,
        Organismo           NVARCHAR(150) NULL,
        Activo              BIT           NOT NULL CONSTRAINT DF_Investigador_Activo DEFAULT(1),
        FechaRegistro       DATETIME2     NOT NULL CONSTRAINT DF_Investigador_FechaRegistro DEFAULT(SYSDATETIME())
    );
END
GO

/* ---------- Auditor ---------- */
IF OBJECT_ID('dbo.Auditor', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Auditor
    (
        Id                 INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Auditor PRIMARY KEY,
        Nombres            NVARCHAR(100) NOT NULL,
        Apellidos          NVARCHAR(100) NOT NULL,
        Identificacion     NVARCHAR(20)  NOT NULL CONSTRAINT UQ_Auditor_Identificacion UNIQUE,
        Email              NVARCHAR(150) NOT NULL CONSTRAINT UQ_Auditor_Email UNIQUE,
        Telefono           NVARCHAR(20)  NULL,
        Direccion          NVARCHAR(200) NULL,
        FechaNacimiento    DATE          NULL,
        NumeroCertificacion NVARCHAR(20) NOT NULL CONSTRAINT UQ_Auditor_NumeroCertificacion UNIQUE,
        TipoAuditoria      NVARCHAR(100) NULL,
        Entidad            NVARCHAR(150) NULL,
        Activo             BIT           NOT NULL CONSTRAINT DF_Auditor_Activo DEFAULT(1),
        FechaRegistro      DATETIME2     NOT NULL CONSTRAINT DF_Auditor_FechaRegistro DEFAULT(SYSDATETIME())
    );
END
GO

/* ---------- Admin inicial (usuario: admin / contrasena: Admin123!) ----------
   El hash es PBKDF2 (SHA256, 100000 iteraciones) con formato:
   iteraciones.saltBase64.hashBase64
   Cambia la contrasena tras el primer inicio de sesion. */
IF NOT EXISTS (SELECT 1 FROM dbo.Admin WHERE NombreUsuario = 'admin')
BEGIN
    INSERT INTO dbo.Admin (Nombres, Apellidos, Identificacion, Email, NombreUsuario, ContrasenaHash)
    VALUES (N'Administrador', N'Sistema', N'0000000000', N'admin@legaltech.local', N'admin',
            N'100000.nzrJpAXTbV+6QNoIJqcjfw==.b+bxp+y7Zq7nCi6MuXlAgFdkq3U+MgL7zejfcMb5kNE=');
END
GO

PRINT 'Tablas de LegalTech creadas correctamente.';
GO
