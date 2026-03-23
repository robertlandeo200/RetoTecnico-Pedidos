create database BDPedidos
go

CREATE TABLE Pedidos (
    Id INT IDENTITY PRIMARY KEY,
    NumeroPedido VARCHAR(50) NOT NULL UNIQUE,
    Cliente VARCHAR(150) NOT NULL,
    Fecha DATETIME NOT NULL,
    Total DECIMAL(10,2) NOT NULL,
    Estado VARCHAR(50) NOT NULL
);