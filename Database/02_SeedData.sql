/**
 * 02_SeedData.sql
 * Script para insertar datos iniciales (semilla)
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 * 
 * NOTA: Las contraseñas deben ser hasheadas en la aplicación.
 * Este script usa valores placeholder que serán reemplazados.
 */

USE KanbanSystemDB;
GO

-- Insertar Roles
IF NOT EXISTS (SELECT * FROM Roles WHERE Name = 'Admin')
BEGIN
    INSERT INTO Roles (Name, Description, CreatedAt, IsActive)
    VALUES 
        ('Admin', 'Administrador del sistema con acceso completo', GETUTCDATE(), 1),
        ('User', 'Usuario estándar con permisos limitados', GETUTCDATE(), 1),
        ('Teacher', 'Profesor con permisos para gestionar proyectos', GETUTCDATE(), 1);
    
    PRINT 'Roles insertados exitosamente';
END
ELSE
BEGIN
    PRINT 'Los roles ya existen, omitiendo inserción';
END
GO

-- Insertar Usuario Administrador por defecto
-- NOTA: El password hash debe ser generado por la aplicación
-- Password temporal: Admin123! (CAMBIAR EN PRODUCCIÓN)
IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'admin')
BEGIN
    DECLARE @AdminRoleId INT;
    SELECT @AdminRoleId = Id FROM Roles WHERE Name = 'Admin';
    
    INSERT INTO Users (FullName, Email, Username, PasswordHash, PasswordSalt, RoleId, CreatedAt, IsActive)
    VALUES (
        'Administrador del Sistema',
        'admin@kanban.com',
        'admin',
        'PLACEHOLDER_HASH_TO_BE_GENERATED_BY_APP', -- Este valor debe ser generado por la app
        'PLACEHOLDER_SALT_TO_BE_GENERATED_BY_APP', -- Este valor debe ser generado por la app
        @AdminRoleId,
        GETUTCDATE(),
        1
    );
    
    PRINT 'Usuario administrador creado';
    PRINT 'IMPORTANTE: Actualizar el hash y salt de la contraseña usando la aplicación';
END
ELSE
BEGIN
    PRINT 'El usuario admin ya existe';
END
GO

-- Insertar Proyecto de ejemplo
IF NOT EXISTS (SELECT * FROM Projects WHERE Name = 'Proyecto de Demostración')
BEGIN
    DECLARE @AdminUserId INT;
    SELECT @AdminUserId = Id FROM Users WHERE Username = 'admin';
    
    INSERT INTO Projects (Name, Description, StartDate, CreatedByUserId, CreatedAt, IsActive)
    VALUES (
        'Proyecto de Demostración',
        'Proyecto inicial para probar el sistema Kanban',
        GETUTCDATE(),
        @AdminUserId,
        GETUTCDATE(),
        1
    );
    
    PRINT 'Proyecto de demostración creado';
END
GO

-- Insertar Tareas de ejemplo
IF NOT EXISTS (SELECT * FROM Tasks WHERE Title = 'Tarea de ejemplo 1')
BEGIN
    DECLARE @ProjectId INT;
    SELECT @ProjectId = Id FROM Projects WHERE Name = 'Proyecto de Demostración';
    
    INSERT INTO Tasks (Title, Description, Status, Priority, [Order], ProjectId, CreatedAt, IsActive)
    VALUES 
        ('Tarea de ejemplo 1', 'Esta es una tarea pendiente de ejemplo', 0, 1, 1, @ProjectId, GETUTCDATE(), 1),
        ('Tarea de ejemplo 2', 'Esta es una tarea en progreso de ejemplo', 1, 2, 1, @ProjectId, GETUTCDATE(), 1),
        ('Tarea de ejemplo 3', 'Esta es una tarea completada de ejemplo', 2, 0, 1, @ProjectId, GETUTCDATE(), 1);
    
    PRINT 'Tareas de ejemplo creadas';
END
GO

PRINT '=== Datos semilla insertados exitosamente ===';
PRINT 'RECORDATORIO: Actualizar el PasswordHash y PasswordSalt del usuario admin';
