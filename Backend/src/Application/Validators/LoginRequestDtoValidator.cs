/**
 * LoginRequestDtoValidator.cs
 * Validador para solicitud de login
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using FluentValidation;
using KanbanSystem.Application.DTOs.Auth;

namespace KanbanSystem.Application.Validators;

/// <summary>
/// Validador para DTO de solicitud de login
/// </summary>
public class LoginRequestDtoValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestDtoValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("El nombre de usuario es requerido")
            .MaximumLength(100).WithMessage("El nombre de usuario no puede exceder 100 caracteres");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida")
            .MinimumLength(6).WithMessage("La contraseña debe tener al menos 6 caracteres");
    }
}
