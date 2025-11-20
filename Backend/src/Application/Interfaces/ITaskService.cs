/**
 * ITaskService.cs
 * Interfaz para servicios de tareas del Kanban
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using KanbanSystem.Application.DTOs.Task;

namespace KanbanSystem.Application.Interfaces;

/// <summary>
/// Interfaz para servicios de gestión de tareas
/// </summary>
public interface ITaskService
{
    Task<IEnumerable<TaskDto>> GetAllTasksAsync();
    Task<TaskDto?> GetTaskByIdAsync(int id);
    Task<IEnumerable<TaskDto>> GetTasksByProjectIdAsync(int projectId);
    Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto, int createdByUserId);
    Task<TaskDto> UpdateTaskAsync(UpdateTaskDto updateTaskDto);
    Task<bool> DeleteTaskAsync(int id);
    Task<TaskDto> UpdateTaskStatusAsync(UpdateTaskStatusDto updateStatusDto);
    Task<bool> ReorderTasksAsync(ReorderTasksDto reorderDto);
}
