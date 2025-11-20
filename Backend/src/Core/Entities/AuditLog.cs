/**
 * AuditLog.cs
 * Entidad para registrar todas las acciones importantes del sistema
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

namespace KanbanSystem.Core.Entities;

/// <summary>
/// Representa un registro de auditoría de acciones en el sistema
/// </summary>
public class AuditLog : BaseEntity
{
    /// <summary>
    /// Identificador del usuario que realizó la acción
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// Usuario que realizó la acción (navegación)
    /// </summary>
    public virtual User? User { get; set; }

    /// <summary>
    /// Tipo de acción realizada (Create, Update, Delete, Login, etc.)
    /// </summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// Entidad afectada por la acción
    /// </summary>
    public string EntityName { get; set; } = string.Empty;

    /// <summary>
    /// Identificador de la entidad afectada
    /// </summary>
    public int? EntityId { get; set; }

    /// <summary>
    /// Valores antiguos antes del cambio (JSON)
    /// </summary>
    public string? OldValues { get; set; }

    /// <summary>
    /// Valores nuevos después del cambio (JSON)
    /// </summary>
    public string? NewValues { get; set; }

    /// <summary>
    /// Dirección IP desde donde se realizó la acción
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// Información adicional sobre la acción
    /// </summary>
    public string? AdditionalInfo { get; set; }
}
