/**
 * Role.cs
 * Entidad que representa un rol de usuario en el sistema
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

namespace KanbanSystem.Core.Entities;

/// <summary>
/// Representa un rol de usuario con permisos específicos
/// </summary>
public class Role : BaseEntity
{
    /// <summary>
    /// Nombre del rol (Admin, User, Teacher)
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Descripción del rol y sus permisos
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Usuarios que tienen este rol
    /// </summary>
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
