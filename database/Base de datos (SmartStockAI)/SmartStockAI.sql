CREATE DATABASE SmartStockAI;
GO
USE SmartStockAI;
GO

CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    Nombre VARCHAR(100) NOT NULL,
    Correo VARCHAR(100) NOT NULL UNIQUE,
    Clave VARCHAR(100) NOT NULL,
    Rol VARCHAR(50) NOT NULL DEFAULT 'Vendedor',
    Estado BIT NOT NULL DEFAULT 1
);

CREATE TABLE Categoria (
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    Nombre VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(250) NULL,
    Estado BIT NOT NULL DEFAULT 1
);

CREATE TABLE Producto (
    IdProducto INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    IdCategoria INT NOT NULL FOREIGN KEY REFERENCES Categoria(IdCategoria),
    Nombre VARCHAR(120) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    StockActual INT NOT NULL,
    PromedioVentaDiaria DECIMAL(10,2) NOT NULL,
    DiasReposicion INT NOT NULL,
    StockSeguridad INT NOT NULL,
    Estado BIT NOT NULL DEFAULT 1
);

CREATE TABLE Cliente (
    IdCliente INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    Nombre VARCHAR(120) NOT NULL,
    Documento VARCHAR(30) NOT NULL,
    Telefono VARCHAR(30) NULL,
    Estado BIT NOT NULL DEFAULT 1
);

CREATE TABLE Venta (
    IdVenta INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    IdCliente INT NOT NULL FOREIGN KEY REFERENCES Cliente(IdCliente),
    IdUsuario INT NOT NULL FOREIGN KEY REFERENCES Usuario(IdUsuario),
    Fecha DATETIME NOT NULL DEFAULT GETDATE(),
    Total DECIMAL(12,2) NOT NULL DEFAULT 0,
    Estado BIT NOT NULL DEFAULT 1
);

CREATE TABLE DetalleVenta (
    IdVenta INT NOT NULL FOREIGN KEY REFERENCES Venta(IdVenta),
    IdProducto INT NOT NULL FOREIGN KEY REFERENCES Producto(IdProducto),
    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    Subtotal AS (Cantidad * PrecioUnitario),
    PRIMARY KEY (IdVenta, IdProducto)
);
GO

INSERT INTO Usuario (Nombre, Correo, Clave, Rol) VALUES
('Admin SmartStock', 'admin@smartstock.com', '123456', 'Administrador'),
('Vendedor Principal', 'vendedor@smartstock.com', '123456', 'Vendedor');

INSERT INTO Categoria (Nombre, Descripcion) VALUES
('Abarrotes', 'Productos de consumo diario'),
('Bebidas', 'Líquidos y refrescos'),
('Tecnología', 'Accesorios y periféricos');

INSERT INTO Producto (IdCategoria, Nombre, Precio, StockActual, PromedioVentaDiaria, DiasReposicion, StockSeguridad) VALUES
(1, 'Arroz Premium 1Kg', 4500.00, 80, 5.00, 3, 10),
(2, 'Agua Mineral 600ml', 2000.00, 18, 4.00, 4, 5),
(3, 'Cable USB-C Carga Rápida', 25000.00, 0, 2.00, 5, 3);

INSERT INTO Cliente (Nombre, Documento, Telefono) VALUES
('Minimercado La Esquina', '900123456', '3001112233'),
('Carlos Pérez', '1045678910', '3104445566');
GO

CREATE PROCEDURE usp_login_usuario @Correo VARCHAR(100), @Clave VARCHAR(100) AS
BEGIN
    SELECT IdUsuario, Nombre, Correo, Rol, Estado
    FROM Usuario WHERE Correo = @Correo AND Clave = @Clave AND Estado = 1;
END
GO

CREATE PROCEDURE usp_registrar_usuario @Nombre VARCHAR(100), @Correo VARCHAR(100), @Clave VARCHAR(100), @Rol VARCHAR(50) AS
BEGIN INSERT INTO Usuario (Nombre, Correo, Clave, Rol) VALUES (@Nombre, @Correo, @Clave, @Rol); END
GO
CREATE PROCEDURE usp_actualizar_usuario @IdUsuario INT, @Nombre VARCHAR(100), @Correo VARCHAR(100), @Clave VARCHAR(100), @Rol VARCHAR(50) AS
BEGIN UPDATE Usuario SET Nombre=@Nombre, Correo=@Correo, Clave=@Clave, Rol=@Rol WHERE IdUsuario=@IdUsuario; END
GO
CREATE PROCEDURE usp_eliminar_usuario @IdUsuario INT AS
BEGIN UPDATE Usuario SET Estado = 0 WHERE IdUsuario = @IdUsuario; END
GO
CREATE PROCEDURE usp_obtener_usuario @IdUsuario INT AS
BEGIN SELECT IdUsuario, Nombre, Correo, Clave, Rol, Estado FROM Usuario WHERE IdUsuario = @IdUsuario AND Estado = 1; END
GO
CREATE PROCEDURE usp_listar_usuarios AS
BEGIN SELECT IdUsuario, Nombre, Correo, Clave, Rol, Estado FROM Usuario WHERE Estado = 1; END
GO

CREATE PROCEDURE usp_registrar_categoria @Nombre VARCHAR(100), @Descripcion VARCHAR(250) AS
BEGIN INSERT INTO Categoria (Nombre, Descripcion) VALUES (@Nombre, @Descripcion); END
GO
CREATE PROCEDURE usp_actualizar_categoria @IdCategoria INT, @Nombre VARCHAR(100), @Descripcion VARCHAR(250) AS
BEGIN UPDATE Categoria SET Nombre=@Nombre, Descripcion=@Descripcion WHERE IdCategoria=@IdCategoria; END
GO
CREATE PROCEDURE usp_eliminar_categoria @IdCategoria INT AS
BEGIN UPDATE Categoria SET Estado = 0 WHERE IdCategoria = @IdCategoria; END
GO
CREATE PROCEDURE usp_obtener_categoria @IdCategoria INT AS
BEGIN SELECT IdCategoria, Nombre, Descripcion, Estado FROM Categoria WHERE IdCategoria = @IdCategoria AND Estado = 1; END
GO
CREATE PROCEDURE usp_listar_categorias AS
BEGIN SELECT IdCategoria, Nombre, Descripcion, Estado FROM Categoria WHERE Estado = 1; END
GO

CREATE PROCEDURE usp_registrar_producto
    @IdCategoria INT, @Nombre VARCHAR(120), @Precio DECIMAL(10,2),
    @StockActual INT, @PromedioVentaDiaria DECIMAL(10,2), @DiasReposicion INT, @StockSeguridad INT
AS
BEGIN
    INSERT INTO Producto (IdCategoria, Nombre, Precio, StockActual, PromedioVentaDiaria, DiasReposicion, StockSeguridad)
    VALUES (@IdCategoria, @Nombre, @Precio, @StockActual, @PromedioVentaDiaria, @DiasReposicion, @StockSeguridad);
END
GO
CREATE PROCEDURE usp_actualizar_producto
    @IdProducto INT, @IdCategoria INT, @Nombre VARCHAR(120), @Precio DECIMAL(10,2),
    @StockActual INT, @PromedioVentaDiaria DECIMAL(10,2), @DiasReposicion INT, @StockSeguridad INT
AS
BEGIN
    UPDATE Producto SET IdCategoria=@IdCategoria, Nombre=@Nombre, Precio=@Precio, StockActual=@StockActual,
        PromedioVentaDiaria=@PromedioVentaDiaria, DiasReposicion=@DiasReposicion, StockSeguridad=@StockSeguridad
    WHERE IdProducto=@IdProducto;
END
GO
CREATE PROCEDURE usp_eliminar_producto @IdProducto INT AS
BEGIN UPDATE Producto SET Estado = 0 WHERE IdProducto = @IdProducto; END
GO
CREATE PROCEDURE usp_obtener_producto @IdProducto INT AS
BEGIN
    SELECT p.IdProducto, p.IdCategoria, c.Nombre AS NombreCategoria, p.Nombre, p.Precio,
           p.StockActual, p.PromedioVentaDiaria, p.DiasReposicion, p.StockSeguridad, p.Estado,
           CAST(CEILING((p.PromedioVentaDiaria * p.DiasReposicion) + p.StockSeguridad) AS INT) AS PuntoReorden,
           CASE
               WHEN p.StockActual <= 0 THEN 'QUIEBRE DE STOCK'
               WHEN p.StockActual <= CEILING((p.PromedioVentaDiaria * p.DiasReposicion) + p.StockSeguridad) THEN 'REABASTECER'
               ELSE 'OPTIMO'
           END AS EstadoStock
    FROM Producto p INNER JOIN Categoria c ON p.IdCategoria = c.IdCategoria
    WHERE p.IdProducto = @IdProducto AND p.Estado = 1;
END
GO
CREATE PROCEDURE usp_listar_productos AS
BEGIN
    SELECT p.IdProducto, p.IdCategoria, c.Nombre AS NombreCategoria, p.Nombre, p.Precio,
           p.StockActual, p.PromedioVentaDiaria, p.DiasReposicion, p.StockSeguridad, p.Estado,
           CAST(CEILING((p.PromedioVentaDiaria * p.DiasReposicion) + p.StockSeguridad) AS INT) AS PuntoReorden,
           CASE
               WHEN p.StockActual <= 0 THEN 'QUIEBRE DE STOCK'
               WHEN p.StockActual <= CEILING((p.PromedioVentaDiaria * p.DiasReposicion) + p.StockSeguridad) THEN 'REABASTECER'
               ELSE 'OPTIMO'
           END AS EstadoStock
    FROM Producto p INNER JOIN Categoria c ON p.IdCategoria = c.IdCategoria
    WHERE p.Estado = 1;
END
GO