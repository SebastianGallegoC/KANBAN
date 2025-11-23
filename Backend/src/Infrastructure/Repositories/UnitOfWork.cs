/**
 * UnitOfWork.cs
 * Implementación del patrón Unit of Work para coordinar transacciones
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using KanbanSystem.Core.Entities;
using KanbanSystem.Core.Interfaces;
using KanbanSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace KanbanSystem.Infrastructure.Repositories;

/// <summary>
/// Implementación del patrón Unit of Work
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    /// <summary>
    /// Constructor del Unit of Work
    /// </summary>
    /// <param name="context">Contexto de base de datos</param>
    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Users = new Repository<User>(context);
        Roles = new Repository<Role>(context);
        Tasks = new Repository<TaskItem>(context);
        Projects = new Repository<Project>(context);
        AuditLogs = new Repository<AuditLog>(context);
    }

    /// <inheritdoc/>
    public IRepository<User> Users { get; }

    /// <inheritdoc/>
    public IRepository<Role> Roles { get; }

    /// <inheritdoc/>
    public IRepository<TaskItem> Tasks { get; }

    /// <inheritdoc/>
    public IRepository<Project> Projects { get; }

    /// <inheritdoc/>
    public IRepository<AuditLog> AuditLogs { get; }

    /// <inheritdoc/>
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    /// <inheritdoc/>
    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    /// <inheritdoc/>
    public async Task CommitAsync()
    {
        try
        {
            await SaveChangesAsync();
            if (_transaction != null)
                await _transaction.CommitAsync();
        }
        catch
        {
            await RollbackAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    /// <inheritdoc/>
    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <summary>
    /// Libera los recursos del Unit of Work
    /// </summary>
    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
