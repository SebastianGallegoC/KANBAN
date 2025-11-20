/**
 * BaseEntity.cs
 * Entidad base con propiedades comunes para todas las entidades del sistema
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

namespace KanbanSystem.Core.Entities;

/// <summary>
/// Clase base abstracta que define propiedades comunes para todas las entidades
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Identificador único de la entidad
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Fecha y hora de creación del registro
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha y hora de última actualización del registro
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Indica si el registro está activo o eliminado lógicamente
    /// </summary>
    public bool IsActive { get; set; } = true;
}
