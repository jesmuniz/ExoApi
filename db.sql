
-- Criação do banco de dados ExoApi
IF NOT EXISTS (
    SELECT name
    FROM sys.databases
    WHERE name = 'ExoApi'
)
BEGIN
    CREATE DATABASE ExoApi;
END;
GO

USE ExoApi;
GO

-- Tabela de usuários
IF OBJECT_ID('Usuarios', 'U') IS NULL
BEGIN
    CREATE TABLE Usuarios (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Nome NVARCHAR(100) NOT NULL,
        Email NVARCHAR(255) NOT NULL UNIQUE,
        SenhaHash NVARCHAR(255) NOT NULL,
        DataCriacao DATETIME2 NOT NULL DEFAULT GETDATE()
    );
END;
GO

-- Tabela de projetos
IF OBJECT_ID('Projetos', 'U') IS NULL
BEGIN
    CREATE TABLE Projetos (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Nome NVARCHAR(150) NOT NULL,
        Descricao NVARCHAR(1000) NULL,
        DataCriacao DATETIME2 NOT NULL DEFAULT GETDATE(),
        DataInicio DATE NULL,
        DataFim DATE NULL,
        Status NVARCHAR(30) NOT NULL DEFAULT 'Planejado',
        UsuarioId INT NOT NULL,

        CONSTRAINT FK_Projetos_Usuarios
            FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id)
    );
END;
GO
