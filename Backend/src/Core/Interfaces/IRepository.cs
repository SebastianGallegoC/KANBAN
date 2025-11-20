/**
 * IRepository.cs
 * Interfaz genérica para operaciones CRUD en repositorios
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using System.Linq.Expressions;
using KanbanSystem.Core.Entities;

namespace KanbanSystem.Core.Interfaces;

/// <summary>
/// Interfaz genérica que define operaciones CRUD para repositorios
/// </summary>
/// <typeparam name="T">Tipo de entidad que hereda de BaseEntity</typeparam>
public interface IRepository<T> where T : BaseEntity
{
    /// <summary>
    /// Obtiene una entidad por su identificador
    /// </summary>
    /// <param name="id">Identificador de la entidad</param>
    /// <returns>Entidad encontrada o null</returns>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// Obtiene todas las entidades
    /// </summary>
    /// <returns>Lista de todas las entidades</returns>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Busca entidades que cumplan un predicado
    /// </summary>
    /// <param name="predicate">Expresión lambda de filtrado</param>
    /// <returns>Lista de entidades que cumplen el predicado</returns>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Agrega una nueva entidad
    /// </summary>
    /// <param name="entity">Entidad a agregar</param>
    /// <returns>Entidad agregada</returns>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// Actualiza una entidad existente
    /// </summary>
    /// <param name="entity">Entidad con los nuevos valores</param>
    /// <returns>Entidad actualizada</returns>
    Task<T> UpdateAsync(T entity);

    /// <summary>
    /// Elimina una entidad (eliminación lógica)
    /// </summary>
    /// <param name="id">Identificador de la entidad a eliminar</param>
    /// <returns>True si se eliminó correctamente</returns>
    Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Cuenta entidades que cumplan un predicado
    /// </summary>
    /// <param name="predicate">Expresión lambda de filtrado (opcional)</param>
    /// <returns>Cantidad de entidades</returns>
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

    /// <summary>
    /// Verifica si existe alguna entidad que cumpla el predicado
    /// </summary>
    /// <param name="predicate">Expresión lambda de filtrado</param>
    /// <returns>True si existe al menos una entidad</returns>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
}
