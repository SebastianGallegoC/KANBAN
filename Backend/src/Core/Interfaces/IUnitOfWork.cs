/**
 * IUnitOfWork.cs
 * Interfaz para patrón Unit of Work que coordina transacciones
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using KanbanSystem.Core.Entities;

namespace KanbanSystem.Core.Interfaces;

/// <summary>
/// Interfaz que define el patrón Unit of Work para coordinar operaciones de repositorio
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Repositorio de usuarios
    /// </summary>
    IRepository<User> Users { get; }

    /// <summary>
    /// Repositorio de roles
    /// </summary>
    IRepository<Role> Roles { get; }

    /// <summary>
    /// Repositorio de tareas
    /// </summary>
    IRepository<TaskItem> Tasks { get; }

    /// <summary>
    /// Repositorio de proyectos
    /// </summary>
    IRepository<Project> Projects { get; }

    /// <summary>
    /// Repositorio de logs de auditoría
    /// </summary>
    IRepository<AuditLog> AuditLogs { get; }

    /// <summary>
    /// Guarda todos los cambios pendientes en la base de datos
    /// </summary>
    /// <returns>Número de registros afectados</returns>
    Task<int> SaveChangesAsync();

    /// <summary>
    /// Inicia una transacción de base de datos
    /// </summary>
    Task BeginTransactionAsync();

    /// <summary>
    /// Confirma la transacción actual
    /// </summary>
    Task CommitAsync();

    /// <summary>
    /// Revierte la transacción actual
    /// </summary>
    Task RollbackAsync();
}
