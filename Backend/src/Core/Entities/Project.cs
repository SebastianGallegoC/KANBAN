/**
 * Project.cs
 * Entidad que representa un proyecto que contiene tareas
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

namespace KanbanSystem.Core.Entities;

/// <summary>
/// Representa un proyecto que agrupa tareas relacionadas
/// </summary>
public class Project : BaseEntity
{
    /// <summary>
    /// Nombre del proyecto
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Descripción del proyecto
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Fecha de inicio del proyecto
    /// </summary>
    public DateTime StartDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Fecha estimada de finalización del proyecto
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Identificador del usuario que creó el proyecto
    /// </summary>
    public int CreatedByUserId { get; set; }

    /// <summary>
    /// Usuario que creó el proyecto (navegación)
    /// </summary>
    public virtual User CreatedByUser { get; set; } = null!;

    /// <summary>
    /// Tareas asociadas al proyecto
    /// </summary>
    public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
