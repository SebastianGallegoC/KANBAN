/**
 * TasksController.cs
 * Controlador para gestión de tareas del Kanban
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using System.Security.Claims;
using KanbanSystem.Application.DTOs.Common;
using KanbanSystem.Application.DTOs.Task;
using KanbanSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanbanSystem.API.Controllers;

/// <summary>
/// Controlador para operaciones CRUD de tareas
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todas las tareas
    /// </summary>
    /// <returns>Lista de tareas</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var tasks = await _taskService.GetAllTasksAsync();
        return Ok(ApiResponse<IEnumerable<TaskDto>>.SuccessResponse(tasks, "Tareas obtenidas exitosamente"));
    }

    /// <summary>
    /// Obtiene una tarea por ID
    /// </summary>
    /// <param name="id">ID de la tarea</param>
    /// <returns>Tarea encontrada</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null)
            return NotFound(ApiResponse<object>.ErrorResponse("Tarea no encontrada", null, 404));

        return Ok(ApiResponse<TaskDto>.SuccessResponse(task, "Tarea obtenida exitosamente"));
    }

    /// <summary>
    /// Obtiene tareas por proyecto
    /// </summary>
    /// <param name="projectId">ID del proyecto</param>
    /// <returns>Lista de tareas del proyecto</returns>
    [HttpGet("project/{projectId}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByProject(int projectId)
    {
        var tasks = await _taskService.GetTasksByProjectIdAsync(projectId);
        return Ok(ApiResponse<IEnumerable<TaskDto>>.SuccessResponse(tasks, "Tareas del proyecto obtenidas exitosamente"));
    }

    /// <summary>
    /// Crea una nueva tarea
    /// </summary>
    /// <param name="createTaskDto">Datos de la tarea</param>
    /// <returns>Tarea creada</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto createTaskDto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var task = await _taskService.CreateTaskAsync(createTaskDto, userId);
        _logger.LogInformation("Tarea {TaskId} creada por usuario {UserId}", task.Id, userId);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, 
            ApiResponse<TaskDto>.SuccessResponse(task, "Tarea creada exitosamente", 201));
    }

    /// <summary>
    /// Actualiza una tarea existente
    /// </summary>
    /// <param name="id">ID de la tarea</param>
    /// <param name="updateTaskDto">Nuevos datos de la tarea</param>
    /// <returns>Tarea actualizada</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto updateTaskDto)
    {
        updateTaskDto.Id = id;
        var task = await _taskService.UpdateTaskAsync(updateTaskDto);
        return Ok(ApiResponse<TaskDto>.SuccessResponse(task, "Tarea actualizada exitosamente"));
    }

    /// <summary>
    /// Elimina una tarea (eliminación lógica)
    /// </summary>
    /// <param name="id">ID de la tarea</param>
    /// <returns>Confirmación de eliminación</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _taskService.DeleteTaskAsync(id);
        if (!result)
            return NotFound(ApiResponse<object>.ErrorResponse("Tarea no encontrada", null, 404));

        return Ok(ApiResponse<object>.SuccessResponse(null, "Tarea eliminada exitosamente"));
    }

    /// <summary>
    /// Actualiza el estado de una tarea (drag & drop en Kanban)
    /// </summary>
    /// <param name="updateStatusDto">Nuevo estado y orden</param>
    /// <returns>Tarea actualizada</returns>
    [HttpPatch("update-status")]
    [ProducesResponseType(typeof(ApiResponse<TaskDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateStatus([FromBody] UpdateTaskStatusDto updateStatusDto)
    {
        var task = await _taskService.UpdateTaskStatusAsync(updateStatusDto);
        return Ok(ApiResponse<TaskDto>.SuccessResponse(task, "Estado de tarea actualizado exitosamente"));
    }

    /// <summary>
    /// Reordena tareas en una columna
    /// </summary>
    /// <param name="reorderDto">Lista de tareas con nuevo orden</param>
    /// <returns>Confirmación de reordenamiento</returns>
    [HttpPatch("reorder")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Reorder([FromBody] ReorderTasksDto reorderDto)
    {
        await _taskService.ReorderTasksAsync(reorderDto);
        return Ok(ApiResponse<object>.SuccessResponse(null, "Tareas reordenadas exitosamente"));
    }
}
