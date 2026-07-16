-- 1. Crear la base de datos
CREATE DATABASE BECAS;
GO

USE BECAS
GO

CREATE TABLE tipos_beca (
    id_tipo INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(60) NOT NULL,
    monto_mensual DECIMAL(8,2) NOT NULL,
    cupo_anual INT NOT NULL,
    activo BIT DEFAULT 1
);

CREATE TABLE aspirantes (
    id_aspirante INT IDENTITY(1,1) PRIMARY KEY,
    dui VARCHAR(10) UNIQUE NOT NULL,
    nombres VARCHAR(60) NOT NULL,
    apellidos VARCHAR(60) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    sexo CHAR(1) NOT NULL,
    telefono VARCHAR(9) NOT NULL,
    correo VARCHAR(80),
    institucion_estudio VARCHAR(100) NOT NULL,
    promedio DECIMAL(4,2) NOT NULL,
    ingreso_familiar DECIMAL(8,2) NOT NULL,
    id_tipo INT NOT NULL,
    fecha_registro DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Aspirante_TipoBeca FOREIGN KEY (id_tipo) REFERENCES tipos_beca(id_tipo)
);

INSERT INTO tipos_beca (nombre, monto_mensual, cupo_anual, activo) VALUES 
('TÃ©cnica', 50.00, 30, 1),
('Universitaria', 100.00, 20, 1),
('Complementaria', 30.00, 50, 1),
('Excelencia', 150.00, 10, 1);
GO

SELECT * FROM aspirantes

