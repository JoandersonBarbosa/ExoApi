CREATE DATABASE ExoApi;
GO

USE ExoApi;
GO

CREATE TABLE Projetos (
    Id INT PRIMARY KEY IDENTITY,
    Titulo VARCHAR(250) NOT NULL,
    StatusProjeto BIT,
    DataInicio DATETIME,
    Tecnologias VARCHAR(250),
    Requisitos VARCHAR(250),
    Area VARCHAR(250)
);
GO

CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY,
    Email VARCHAR(255) NOT NULL UNIQUE,
    Senha VARCHAR(255) NOT NULL,
    Tipo CHAR(1) NOT NULL
);
GO

INSERT INTO Usuarios (Email, Senha, Tipo) VALUES ('admin@email.com', '1234', '1');
INSERT INTO Usuarios (Email, Senha, Tipo) VALUES ('comum@email.com', '1234', '2');
GO
