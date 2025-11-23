/**
 * TaskItem.cs
 * Entidad que representa una tarea en el tablero Kanban
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using KanbanSystem.Core.Enums;

namespace KanbanSystem.Core.Entities;

/// <summary>
/// Representa una tarea individual en el sistema Kanban
/// </summary>
public class TaskItem : BaseEntity
{
    /// <summary>
    /// Título de la tarea
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Descripción detallada de la tarea
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Estado actual de la tarea (Pending, InProgress, Completed)
    /// </summary>
    public Enums.TaskStatus Status { get; set; } = Enums.TaskStatus.Pending;

    /// <summary>
    /// Prioridad de la tarea (Low, Medium, High)
    /// </summary>
    public Enums.TaskPriority Priority { get; set; } = Enums.TaskPriority.Medium;

    /// <summary>
    /// Orden de la tarea dentro de su columna
    /// </summary>
    public int Order { get; set; }

    /// <summary>
    /// Fecha límite para completar la tarea
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// Identificador del proyecto al que pertenece la tarea
    /// </summary>
    public int ProjectId { get; set; }

    /// <summary>
    /// Proyecto al que pertenece la tarea (navegación)
    /// </summary>
    public virtual Project Project { get; set; } = null!;

    /// <summary>
    /// Identificador del usuario asignado a la tarea
    /// </summary>
    public int? AssignedToUserId { get; set; }

    /// <summary>
    /// Usuario asignado a la tarea (navegación)
    /// </summary>
    public virtual User? AssignedToUser { get; set; }
}
