/**
 * TaskStatus.cs
 * Enumeración de estados posibles para una tarea
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

namespace KanbanSystem.Core.Enums;

/// <summary>
/// Estados posibles de una tarea en el tablero Kanban
/// </summary>
public enum TaskStatus
{
    /// <summary>
    /// Tarea pendiente de iniciar
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Tarea en progreso
    /// </summary>
    InProgress = 1,

    /// <summary>
    /// Tarea completada
    /// </summary>
    Completed = 2
}
