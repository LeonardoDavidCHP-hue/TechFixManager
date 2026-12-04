CREATE DATABASE TechFixManager;
GO

USE TechFixManager;
GO

CREATE TABLE Usuarios (
    IdUsuario INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Correo VARCHAR(100) NULL UNIQUE,
    Password VARCHAR(100) NOT NULL,
    Rol VARCHAR(20) NOT NULL
);
GO

CREATE TABLE Clientes (
    IdCliente INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Nombres VARCHAR(100) NOT NULL,
    Apellidos VARCHAR(100) NULL,
    Telefono VARCHAR(20) NULL,
    Correo VARCHAR(100) NULL,
    Direccion VARCHAR(200) NULL
);
GO

CREATE TABLE Equipos (
    IdEquipo INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdCliente INT NOT NULL,
    Tipo VARCHAR(50) NULL,
    Marca VARCHAR(50) NULL,
    Modelo VARCHAR(50) NULL,
    Serie VARCHAR(50) NULL,
    CONSTRAINT FK_Equipos_Clientes_IdCliente
        FOREIGN KEY (IdCliente) REFERENCES Clientes(IdCliente)
);
GO

CREATE TABLE OrdenesServicio (
    IdOrdenServicio INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdEquipo INT NOT NULL,
    FechaRecepcion DATETIME NOT NULL,
    ProblemaReportado VARCHAR(300) NOT NULL,
    Estado VARCHAR(50) NOT NULL,
    Prioridad VARCHAR(50) NOT NULL,
    Observaciones VARCHAR(500) NULL,
    CONSTRAINT FK_OrdenesServicio_Equipos_IdEquipo
        FOREIGN KEY (IdEquipo) REFERENCES Equipos(IdEquipo)
);
GO

CREATE TABLE Reparaciones (
    IdReparacion INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdOrdenServicio INT NULL,
    IdEquipo INT NOT NULL,
    Problema VARCHAR(300) NULL,
    Diagnostico VARCHAR(300) NULL,
    Estado VARCHAR(50) NULL,
    Costo DECIMAL(10,2) NULL,
    FechaIngreso DATE NULL,
    FechaEntrega DATE NULL,
    CONSTRAINT FK_Reparaciones_Equipos_IdEquipo
        FOREIGN KEY (IdEquipo) REFERENCES Equipos(IdEquipo),
    CONSTRAINT FK_Reparaciones_OrdenesServicio_IdOrdenServicio
        FOREIGN KEY (IdOrdenServicio) REFERENCES OrdenesServicio(IdOrdenServicio)
);
GO

--Inserciones
-- 1. Usuarios
INSERT INTO Usuarios (Nombre, Correo, Password, Rol)
VALUES
    ('Admin Taller', 'admin@gmail.com', 'Admin123', 'Admin'),
    ('Tulio triviño', 'tulio@gmail.com', 'Tec456', 'Tecnico'),
    ('Juan Carlos Bodoque', 'tormentachina@gmail.com', 'Recep789', 'Recepcion');
GO

-- 2. Clientes
INSERT INTO Clientes (Nombres, Apellidos, Telefono, Correo, Direccion)
VALUES
    ('Diego Alonso', 'Rojas Paredes', '987654321', 'diego@gmail.com', 'Av. Universitaria 4520, Los Olivos'),
    ('Lucia Fernanda', 'Huaman Torres', '945123789', 'lucia@gmail.com', 'Jr. Zepita 310, Breña');
GO

-- 3. Equipos 
INSERT INTO Equipos (IdCliente, Tipo, Marca, Modelo, Serie)
VALUES
    (1, 'Laptop', 'Lenovo', 'ThinkPad E14', 'PF3ABC12'),
    (1, 'PC Escritorio', 'ASUS', 'Prime B550M', 'SN-ASUS-9981'),
    (2, 'Laptop', 'HP', 'Pavilion 15', '5CD210X4K9');
GO

-- 4. Ordenes de Servicio 
INSERT INTO OrdenesServicio (IdEquipo, FechaRecepcion, ProblemaReportado, Estado, Prioridad, Observaciones)
VALUES
    (1, '2026-12-04 09:30:00', 'No enciende y parpadea el LED de carga', 'En revision', 'Alta', 'Incluye cargador original'),
    (2, '2026-12-04 10:15:00', 'Sistema muy lento y reinicios inesperados', 'Pendiente', 'Media', 'Solicita respaldo de archivos'),
    (3, '2026-12-04 11:00:00', 'Pantalla con lineas verticales al mover la bisagra', 'En reparacion', 'Media', 'Sin rayones en carcasa');
GO

-- 5. Reparaciones
INSERT INTO Reparaciones (IdOrdenServicio, IdEquipo, Problema, Diagnostico, Estado, Costo, FechaIngreso, FechaEntrega)
VALUES
    (1, 1, 'No enciende al presionar power', 'Corto en etapa de alimentacion de placa', 'En proceso', 120.00, '2026-12-04', NULL),
    (2, 2, 'Lentitud extrema y pantallazos', 'Disco con sectores dañados y exceso de polvo', 'Diagnostico', 85.00, '2026-12-04', NULL),
    (3, 3, 'Falla de video en pantalla', 'Cable flex desgastado por apertura', 'Finalizado', 95.00, '2026-12-03', '2026-12-04');
GO