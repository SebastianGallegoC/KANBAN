/**
 * User.cs
 * Entidad que representa un usuario del sistema
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

namespace KanbanSystem.Core.Entities;

/// <summary>
/// Representa un usuario del sistema con información de autenticación y perfil
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// Nombre completo del usuario
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Correo electrónico único del usuario
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Nombre de usuario único para login
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Hash de la contraseña del usuario
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Salt usado para el hash de la contraseña
    /// </summary>
    public string PasswordSalt { get; set; } = string.Empty;

    /// <summary>
    /// Token de actualización para renovar JWT
    /// </summary>
    public string? RefreshToken { get; set; }

    /// <summary>
    /// Fecha de expiración del refresh token
    /// </summary>
    public DateTime? RefreshTokenExpiry { get; set; }

    /// <summary>
    /// Identificador del rol asignado al usuario
    /// </summary>
    public int RoleId { get; set; }

    /// <summary>
    /// Rol asignado al usuario (navegación)
    /// </summary>
    public virtual Role Role { get; set; } = null!;

    /// <summary>
    /// Tareas asignadas al usuario
    /// </summary>
    public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();

    /// <summary>
    /// Proyectos creados por el usuario
    /// </summary>
    public virtual ICollection<Project> CreatedProjects { get; set; } = new List<Project>();
}
