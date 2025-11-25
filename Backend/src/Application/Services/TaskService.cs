/**
 * TaskService.cs
 * Servicio para gestión de tareas del Kanban
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using KanbanSystem.Application.DTOs.Task;
using KanbanSystem.Application.Interfaces;
using KanbanSystem.Core.Entities;
using KanbanSystem.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KanbanSystem.Application.Services;

/// <summary>
/// Implementación del servicio de tareas
/// </summary>
public class TaskService : ITaskService
{
    private readonly IUnitOfWork _unitOfWork;

    public TaskService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
    {
        var tasks = await _unitOfWork.Tasks.GetAllAsync();
        var taskDtos = new List<TaskDto>();

        foreach (var task in tasks)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(task.ProjectId);
            var assignedUser = task.AssignedToUserId.HasValue
                ? await _unitOfWork.Users.GetByIdAsync(task.AssignedToUserId.Value)
                : null;

            taskDtos.Add(MapToDto(task, project!, assignedUser));
        }

        return taskDtos.OrderBy(t => t.Order);
    }

    public async Task<TaskDto?> GetTaskByIdAsync(int id)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(id);
        if (task == null) return null;

        var project = await _unitOfWork.Projects.GetByIdAsync(task.ProjectId);
        var assignedUser = task.AssignedToUserId.HasValue
            ? await _unitOfWork.Users.GetByIdAsync(task.AssignedToUserId.Value)
            : null;

        return MapToDto(task, project!, assignedUser);
    }

    public async Task<IEnumerable<TaskDto>> GetTasksByProjectIdAsync(int projectId)
    {
        var tasks = await _unitOfWork.Tasks.FindAsync(t => t.ProjectId == projectId);
        var project = await _unitOfWork.Projects.GetByIdAsync(projectId);
        var taskDtos = new List<TaskDto>();

        foreach (var task in tasks)
        {
            var assignedUser = task.AssignedToUserId.HasValue
                ? await _unitOfWork.Users.GetByIdAsync(task.AssignedToUserId.Value)
                : null;

            taskDtos.Add(MapToDto(task, project!, assignedUser));
        }

        return taskDtos.OrderBy(t => t.Order);
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto, int createdByUserId)
    {
        // Validar que el proyecto existe y está activo
        var project = await _unitOfWork.Projects.GetByIdAsync(createTaskDto.ProjectId);
        if (project == null)
            throw new ArgumentException($"El proyecto con ID {createTaskDto.ProjectId} no existe o está inactivo.");

        // Validar que el usuario asignado existe y está activo (si se especifica)
        if (createTaskDto.AssignedToUserId.HasValue)
        {
            var assignedUser = await _unitOfWork.Users.GetByIdAsync(createTaskDto.AssignedToUserId.Value);
            if (assignedUser == null)
                throw new ArgumentException($"El usuario asignado con ID {createTaskDto.AssignedToUserId.Value} no existe o está inactivo.");
        }

        var tasks = await _unitOfWork.Tasks.FindAsync(t => t.ProjectId == createTaskDto.ProjectId);
        var maxOrder = tasks.Any() ? tasks.Max(t => t.Order) : 0;

        var task = new TaskItem
        {
            Title = createTaskDto.Title,
            Description = createTaskDto.Description,
            Priority = createTaskDto.Priority,
            DueDate = createTaskDto.DueDate,
            ProjectId = createTaskDto.ProjectId,
            AssignedToUserId = createTaskDto.AssignedToUserId,
            Order = maxOrder + 1,
            Status = Core.Enums.TaskStatus.Pending
        };

        await _unitOfWork.Tasks.AddAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return (await GetTaskByIdAsync(task.Id))!;
    }

    public async Task<TaskDto> UpdateTaskAsync(UpdateTaskDto updateTaskDto)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(updateTaskDto.Id);
        if (task == null)
            throw new KeyNotFoundException($"Tarea con ID {updateTaskDto.Id} no encontrada");

        task.Title = updateTaskDto.Title;
        task.Description = updateTaskDto.Description;
        task.Priority = updateTaskDto.Priority;
        task.DueDate = updateTaskDto.DueDate;
        task.AssignedToUserId = updateTaskDto.AssignedToUserId;

        await _unitOfWork.Tasks.UpdateAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return (await GetTaskByIdAsync(task.Id))!;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var result = await _unitOfWork.Tasks.DeleteAsync(id);
        if (result)
        {
            await _unitOfWork.SaveChangesAsync();
        }
        return result;
    }

    public async Task<TaskDto> UpdateTaskStatusAsync(UpdateTaskStatusDto updateStatusDto)
    {
        var task = await _unitOfWork.Tasks.GetByIdAsync(updateStatusDto.TaskId);
        if (task == null)
            throw new KeyNotFoundException($"Tarea con ID {updateStatusDto.TaskId} no encontrada");

        task.Status = updateStatusDto.NewStatus;
        task.Order = updateStatusDto.NewOrder;

        await _unitOfWork.Tasks.UpdateAsync(task);
        await _unitOfWork.SaveChangesAsync();

        return (await GetTaskByIdAsync(task.Id))!;
    }

    public async Task<bool> ReorderTasksAsync(ReorderTasksDto reorderDto)
    {
        foreach (var taskOrder in reorderDto.Tasks)
        {
            var task = await _unitOfWork.Tasks.GetByIdAsync(taskOrder.TaskId);
            if (task != null)
            {
                task.Order = taskOrder.Order;
                await _unitOfWork.Tasks.UpdateAsync(task);
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private TaskDto MapToDto(TaskItem task, Project project, Core.Entities.User? assignedUser)
    {
        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            Order = task.Order,
            DueDate = task.DueDate,
            ProjectId = task.ProjectId,
            ProjectName = project.Name,
            AssignedToUserId = task.AssignedToUserId,
            AssignedToUserName = assignedUser?.FullName,
            CreatedAt = task.CreatedAt
        };
    }
}
