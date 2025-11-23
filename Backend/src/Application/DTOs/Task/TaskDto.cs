/**
 * TaskDto.cs
 * DTOs para operaciones con tareas del Kanban
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using KanbanSystem.Core.Enums;

namespace KanbanSystem.Application.DTOs.Task;

/// <summary>
/// DTO para retornar información de tarea
/// </summary>
public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public KanbanSystem.Core.Enums.TaskStatus Status { get; set; }
    public KanbanSystem.Core.Enums.TaskPriority Priority { get; set; }
    public int Order { get; set; }
    public DateTime? DueDate { get; set; }
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public int? AssignedToUserId { get; set; }
    public string? AssignedToUserName { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO para crear una nueva tarea
/// </summary>
public class CreateTaskDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public KanbanSystem.Core.Enums.TaskPriority Priority { get; set; } = KanbanSystem.Core.Enums.TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public int ProjectId { get; set; }
    public int? AssignedToUserId { get; set; }
}

/// <summary>
/// DTO para actualizar una tarea existente
/// </summary>
public class UpdateTaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public KanbanSystem.Core.Enums.TaskPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public int? AssignedToUserId { get; set; }
}

/// <summary>
/// DTO para cambiar el estado de una tarea en el Kanban
/// </summary>
public class UpdateTaskStatusDto
{
    public int TaskId { get; set; }
    public KanbanSystem.Core.Enums.TaskStatus NewStatus { get; set; }
    public int NewOrder { get; set; }
}

/// <summary>
/// DTO para reordenar tareas en una columna
/// </summary>
public class ReorderTasksDto
{
    public List<TaskOrderDto> Tasks { get; set; } = new();
}

/// <summary>
/// DTO para orden de tarea individual
/// </summary>
public class TaskOrderDto
{
    public int TaskId { get; set; }
    public int Order { get; set; }
}
