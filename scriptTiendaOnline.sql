
/*--------------------------------------------------------------------SOLO SE EJECUTA SI LA BASE DE DATOS NO EXISTE--------------------------------------------------*/
--BASE DE DATOS DE SERIES
--IF NOT EXISTS (
--    SELECT name 
--    FROM sys.databases 
--    WHERE name = 'BD_TIENDA_ONLINE'
--)
--BEGIN
--    CREATE DATABASE BD_TIENDA_ONLINE;
--    PRINT 'Base de datos creada correctamente.';
--END
--ELSE
--BEGIN
--    PRINT 'La base de datos ya existe.';
--END

USE BD_TIENDA_ONLINE
GO
/*_____________________________________________________________________ CREACION DE TABLAS Y CAMPOS ___________________________________________________________________*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblClientes')
BEGIN
    CREATE TABLE tblClientes (
        Identificacion VARCHAR(MAX) NOT NULL,
        TipoDeIdentificacion INT NULL,
        Nombre VARCHAR(MAX) NULL,
        SegundoNombre VARCHAR(MAX) NULL,
        PrimerApellido VARCHAR(MAX) NULL,
        SegundoApellido VARCHAR(MAX) NULL,
        Email VARCHAR(MAX) NOT NULL,
        FechaDeNacimiento DATETIME NULL,
        FechaRegistro DATETIME DEFAULT GETDATE(),
        Direccion VARCHAR(MAX) NULL,
        Telefono VARCHAR(MAX) NULL,
        Celular VARCHAR(MAX) NULL,
        bitEstado BIT NULL,
        Foto VARBINARY(MAX),
        ContactoDeReferencia VARCHAR(MAX),
        GeneroPersona INT NULL
    );

    PRINT 'Tabla tblClientes creada correctamente.';
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblEmpleados')
BEGIN
    CREATE TABLE tblEmpleados (
        Identificacion VARCHAR(MAX) NOT NULL,
        TipoDeIdentificacion INT NULL,
        Nombre VARCHAR(MAX) NULL,
        SegundoNombre VARCHAR(MAX) NULL,
        PrimerApellido VARCHAR(MAX) NULL,
        SegundoApellido VARCHAR(MAX) NULL,
        Email VARCHAR(MAX) NOT NULL,
        FechaDeNacimiento DATETIME NULL,
        FechaRegistro DATETIME DEFAULT GETDATE(),
        Direccion VARCHAR(MAX) NULL,
        Telefono VARCHAR(MAX) NULL,
        Celular VARCHAR(MAX) NULL,
        bitEstado BIT NULL,
        Foto VARBINARY(MAX),
        ContactoDeReferencia VARCHAR(MAX),
        GeneroPersona INT NULL
    );

    PRINT 'Tabla tblEmpleados creada correctamente.';
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblLogin')
BEGIN
    CREATE TABLE tblLogin (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Usuario VARCHAR(50) NOT NULL UNIQUE,
        Correo VARCHAR(100) NOT NULL UNIQUE,
        PasswordHash VARCHAR(255) NOT NULL,
        Estado BIT DEFAULT 1,
        FechaCreacion DATETIME DEFAULT GETDATE(),
        UltimoLogin DATETIME NULL
    );

    PRINT 'Tabla tblLogin creada correctamente.';
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblTiposDeIdentificacion')
BEGIN
    CREATE TABLE tblTiposDeIdentificacion (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Nombre VARCHAR(MAX) NULL
    );

    PRINT 'Tabla tblTiposDeIdentificacion creada correctamente.';
END

--Inserción de campos básicos de Tipos de identificación
IF NOT EXISTS(SELECT * FROM tblTiposDeIdentificacion WHERE Id = 1 AND Nombre = 'Cédula de ciudadanía')
BEGIN
    INSERT INTO tblTiposDeIdentificacion (Nombre) VALUES ('Cédula de ciudadanía')
END

IF NOT EXISTS(SELECT * FROM tblTiposDeIdentificacion WHERE Id = 2 AND Nombre = 'Cédula de extranjería')
BEGIN
    INSERT INTO tblTiposDeIdentificacion (Nombre) VALUES ('Cédula de extranjería')
END

IF NOT EXISTS(SELECT * FROM tblTiposDeIdentificacion WHERE Id = 3 AND Nombre = 'Tarjeta de identidad')
BEGIN
    INSERT INTO tblTiposDeIdentificacion (Nombre) VALUES ('Tarjeta de identidad')
END

IF NOT EXISTS(SELECT * FROM tblTiposDeIdentificacion WHERE Id = 4 AND Nombre = 'Pasaporte')
BEGIN
    INSERT INTO tblTiposDeIdentificacion (Nombre) VALUES ('Pasaporte')
END

IF NOT EXISTS(SELECT * FROM tblTiposDeIdentificacion WHERE Id = 5 AND Nombre = 'NIT')
BEGIN
    INSERT INTO tblTiposDeIdentificacion (Nombre) VALUES ('NIT')
END

IF NOT EXISTS(SELECT * FROM tblTiposDeIdentificacion WHERE Id = 6 AND Nombre = 'Registro civil')
BEGIN
    INSERT INTO tblTiposDeIdentificacion (Nombre) VALUES ('Registro civil')
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblTiposDeGenero')
BEGIN
    CREATE TABLE tblTiposDeGenero (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Nombre VARCHAR(MAX) NULL
    );

    PRINT 'Tabla tblTiposDeGenero creada correctamente.';
END

--Inserción de campos básicos de Tipos de género
IF NOT EXISTS(SELECT * FROM tblTiposDeGenero WHERE Id = 1 AND Nombre = 'Masculino')
BEGIN
    INSERT INTO tblTiposDeGenero (Nombre) VALUES ('Masculino')
END

IF NOT EXISTS(SELECT * FROM tblTiposDeGenero WHERE Id = 2 AND Nombre = 'Femenino')
BEGIN
    INSERT INTO tblTiposDeGenero (Nombre) VALUES ('Femenino')
END

IF NOT EXISTS(SELECT * FROM tblTiposDeGenero WHERE Id = 3 AND Nombre = 'No binario')
BEGIN
    INSERT INTO tblTiposDeGenero (Nombre) VALUES ('No binario')
END

IF NOT EXISTS(SELECT * FROM tblTiposDeGenero WHERE Id = 4 AND Nombre = 'Prefiero no decirlo')
BEGIN
    INSERT INTO tblTiposDeGenero (Nombre) VALUES ('Prefiero no decirlo')
END

IF NOT EXISTS(SELECT * FROM tblTiposDeGenero WHERE Id = 5 AND Nombre = 'Otro')
BEGIN
    INSERT INTO tblTiposDeGenero (Nombre) VALUES ('Otro')
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'tblProductos')
BEGIN
    CREATE TABLE tblProductos (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Codigo NVARCHAR(50) UNIQUE NOT NULL,
        Nombre NVARCHAR(200) NOT NULL,
        Descripcion NVARCHAR(MAX),
        PrecioCompra DECIMAL(18,2) NOT NULL,
        PrecioVenta DECIMAL(18,2) NOT NULL,
        Stock INT DEFAULT 0,
        StockMinimo INT DEFAULT 0,
        CategoriaId INT,
        MarcaId INT,
        ImagenUrl NVARCHAR(500),
        CodigoBarras NVARCHAR(100),
        Peso DECIMAL(10,2) NULL,
        Estado BIT DEFAULT 1,
        FechaVencimiento DATE NULL,
        FechaCreacion DATETIME DEFAULT GETDATE(),
        FechaActualizacion DATETIME NULL
    );

    PRINT 'Tabla tblProductos creada correctamente.';
END


/*_____________________________________________________________________ FIN CREACION DE TABLAS Y CAMPOS ___________________________________________________________________*/

/*_____________________________________________________________________ ININIO PROCEDIMIENTOS ALMACENADOS ___________________________________________________________________*/

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_Login_ObtenerUsuario]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[sp_Login_ObtenerUsuario] AS' 
END
GO

ALTER PROCEDURE sp_Login_ObtenerUsuario
    @Usuario VARCHAR(MAX),
    @contrasenia VARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Usuario,
        Correo,
        PasswordHash,
        Estado,
        FechaCreacion,
        UltimoLogin
    FROM tblLogin
    WHERE (Usuario = @Usuario OR Correo = @Usuario)
    AND PasswordHash = @contrasenia
END
GO

/*_____________________________________________________________________ FIN PROCEDIMIENTOS ALMACENADOS ___________________________________________________________________*/