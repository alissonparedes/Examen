CREATE DATABASE HotelDB;
GO
USE HotelDB;
GO
CREATE TABLE Habitaciones (
    habitacion_id INT IDENTITY(1,1) PRIMARY KEY,
    numero        VARCHAR(10)   NOT NULL UNIQUE,
    tipo          VARCHAR(30)   NOT NULL,          -- Simple, Doble, Suite
    precio        DECIMAL(10,2) NOT NULL CHECK (precio > 0),
    disponible    BIT           NOT NULL DEFAULT 1 -- 1 = habilitada para reservar
);
CREATE TABLE Huespedes (
    huesped_id INT IDENTITY(1,1) PRIMARY KEY,
    nombre     VARCHAR(60)  NOT NULL,
    apellido   VARCHAR(60)  NOT NULL,
    email      VARCHAR(120) NOT NULL UNIQUE,
    telefono   VARCHAR(20)  NULL
);
CREATE TABLE Reservas (
    reserva_id     INT IDENTITY(1,1) PRIMARY KEY,
    habitacion_id  INT NOT NULL REFERENCES Habitaciones(habitacion_id),
    huesped_id     INT NOT NULL REFERENCES Huespedes(huesped_id),
    fecha_entrada  DATE NOT NULL,
    fecha_salida   DATE NOT NULL,
    total          DECIMAL(10,2) NOT NULL,
    estado         VARCHAR(15) NOT NULL DEFAULT 'Activa', -- Activa, Cancelada
    CONSTRAINT CK_Reservas_Fechas CHECK (fecha_salida > fecha_entrada)
);
CREATE INDEX IX_Reservas_Habitacion_Fechas ON Reservas(habitacion_id, fecha_entrada, fecha_salida);

INSERT INTO Habitaciones (numero, tipo, precio) VALUES ('101','Simple',45),('102','Doble',70),('201','Suite',120);
INSERT INTO Huespedes (nombre, apellido, email, telefono) VALUES ('Ana','Torres','ana@mail.com','0991234567');
