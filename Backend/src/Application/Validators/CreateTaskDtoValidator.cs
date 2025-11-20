/**
 * CreateTaskDtoValidator.cs
 * Validador para creación de tareas
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using FluentValidation;
using KanbanSystem.Application.DTOs.Task;

namespace KanbanSystem.Application.Validators;

/// <summary>
/// Validador para DTO de creación de tarea
/// </summary>
public class CreateTaskDtoValidator : AbstractValidator<CreateTaskDto>
{
    public CreateTaskDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título es requerido")
            .MaximumLength(200).WithMessage("El título no puede exceder 200 caracteres");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("La descripción no puede exceder 2000 caracteres");

        RuleFor(x => x.ProjectId)
            .GreaterThan(0).WithMessage("Debe especificar un proyecto válido");

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.UtcNow).WithMessage("La fecha límite debe ser futura")
            .When(x => x.DueDate.HasValue);
    }
}
