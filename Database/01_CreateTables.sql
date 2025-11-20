/**
 * 01_CreateTables.sql
 * Script para crear todas las tablas de la base de datos
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 * 
 * INSTRUCCIONES:
 * 1. Reemplazar las credenciales falsas en la conexión
 * 2. Ejecutar este script en SQL Server Management Studio
 * 3. Verificar que todas las tablas se crearon correctamente
 */

-- Crear base de datos si no existe
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'KanbanSystemDB')
BEGIN
    CREATE DATABASE KanbanSystemDB;
END
GO

USE KanbanSystemDB;
GO

-- Tabla de Roles
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Roles')
BEGIN
    CREATE TABLE Roles (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL UNIQUE,
        Description NVARCHAR(500),
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        IsActive BIT NOT NULL DEFAULT 1
    );
    
    CREATE INDEX IX_Roles_Name ON Roles(Name);
END
GO

-- Tabla de Usuarios
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        Id INT PRIMARY KEY IDENTITY(1,1),
        FullName NVARCHAR(200) NOT NULL,
        Email NVARCHAR(200) NOT NULL UNIQUE,
        Username NVARCHAR(100) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(MAX) NOT NULL,
        PasswordSalt NVARCHAR(MAX) NOT NULL,
        RefreshToken NVARCHAR(MAX) NULL,
        RefreshTokenExpiry DATETIME2 NULL,
        RoleId INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(Id)
    );
    
    CREATE INDEX IX_Users_Email ON Users(Email);
    CREATE INDEX IX_Users_Username ON Users(Username);
    CREATE INDEX IX_Users_RoleId ON Users(RoleId);
END
GO

-- Tabla de Proyectos
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Projects')
BEGIN
    CREATE TABLE Projects (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(200) NOT NULL,
        Description NVARCHAR(2000),
        StartDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        EndDate DATETIME2 NULL,
        CreatedByUserId INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_Projects_Users FOREIGN KEY (CreatedByUserId) REFERENCES Users(Id)
    );
    
    CREATE INDEX IX_Projects_CreatedByUserId ON Projects(CreatedByUserId);
END
GO

-- Tabla de Tareas
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tasks')
BEGIN
    CREATE TABLE Tasks (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Title NVARCHAR(200) NOT NULL,
        Description NVARCHAR(2000),
        Status INT NOT NULL DEFAULT 0, -- 0=Pending, 1=InProgress, 2=Completed
        Priority INT NOT NULL DEFAULT 1, -- 0=Low, 1=Medium, 2=High
        [Order] INT NOT NULL DEFAULT 0,
        DueDate DATETIME2 NULL,
        ProjectId INT NOT NULL,
        AssignedToUserId INT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_Tasks_Projects FOREIGN KEY (ProjectId) REFERENCES Projects(Id) ON DELETE CASCADE,
        CONSTRAINT FK_Tasks_Users FOREIGN KEY (AssignedToUserId) REFERENCES Users(Id) ON DELETE SET NULL
    );
    
    CREATE INDEX IX_Tasks_Status ON Tasks(Status);
    CREATE INDEX IX_Tasks_Order ON Tasks([Order]);
    CREATE INDEX IX_Tasks_ProjectId ON Tasks(ProjectId);
    CREATE INDEX IX_Tasks_AssignedToUserId ON Tasks(AssignedToUserId);
END
GO

-- Tabla de Auditoría
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AuditLogs')
BEGIN
    CREATE TABLE AuditLogs (
        Id INT PRIMARY KEY IDENTITY(1,1),
        UserId INT NULL,
        Action NVARCHAR(100) NOT NULL,
        EntityName NVARCHAR(100) NOT NULL,
        EntityId INT NULL,
        OldValues NVARCHAR(MAX) NULL,
        NewValues NVARCHAR(MAX) NULL,
        IpAddress NVARCHAR(45) NULL,
        AdditionalInfo NVARCHAR(MAX) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NULL,
        IsActive BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_AuditLogs_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE SET NULL
    );
    
    CREATE INDEX IX_AuditLogs_Action ON AuditLogs(Action);
    CREATE INDEX IX_AuditLogs_CreatedAt ON AuditLogs(CreatedAt);
    CREATE INDEX IX_AuditLogs_UserId ON AuditLogs(UserId);
END
GO

PRINT 'Tablas creadas exitosamente';
