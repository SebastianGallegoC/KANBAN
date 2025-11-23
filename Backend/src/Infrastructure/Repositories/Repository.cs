/**
 * Repository.cs
 * Implementación genérica del repositorio con Entity Framework Core
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using System.Linq.Expressions;
using KanbanSystem.Core.Entities;
using KanbanSystem.Core.Interfaces;
using KanbanSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KanbanSystem.Infrastructure.Repositories;

/// <summary>
/// Implementación genérica del repositorio para operaciones CRUD
/// </summary>
/// <typeparam name="T">Tipo de entidad que hereda de BaseEntity</typeparam>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    /// <summary>
    /// Constructor del repositorio
    /// </summary>
    /// <param name="context">Contexto de base de datos</param>
    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    /// <inheritdoc/>
    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.Id == id && e.IsActive);
    }

    /// <inheritdoc/>
    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.Where(e => e.IsActive).ToListAsync();
    }

    /// <inheritdoc/>
    public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).Where(e => e.IsActive).ToListAsync();
    }

    /// <inheritdoc/>
    public virtual async Task<T> AddAsync(T entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.IsActive = true;
        await _dbSet.AddAsync(entity);
        return entity;
    }

    /// <inheritdoc/>
    public virtual async Task<T> UpdateAsync(T entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _dbSet.Update(entity);
        return await Task.FromResult(entity);
    }

    /// <inheritdoc/>
    public virtual async Task<bool> DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;

        // Eliminación lógica
        entity.IsActive = false;
        entity.UpdatedAt = DateTime.UtcNow;
        await UpdateAsync(entity);
        return true;
    }

    /// <inheritdoc/>
    public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
    {
        if (predicate == null)
            return await _dbSet.Where(e => e.IsActive).CountAsync();

        return await _dbSet.Where(predicate).Where(e => e.IsActive).CountAsync();
    }

    /// <inheritdoc/>
    public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.AnyAsync(predicate);
    }
}
