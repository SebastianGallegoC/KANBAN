/**
 * IReportService.cs
 * Interfaz para servicios de exportación de reportes
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

namespace KanbanSystem.Application.Interfaces;

/// <summary>
/// Interfaz para servicios de generación de reportes
/// </summary>
public interface IReportService
{
    /// <summary>
    /// Genera reporte de tareas en formato PDF
    /// </summary>
    /// <param name="projectId">ID del proyecto (opcional)</param>
    /// <returns>Array de bytes del PDF</returns>
    Task<byte[]> GenerateTasksPdfReportAsync(int? projectId = null);

    /// <summary>
    /// Genera reporte de tareas en formato Excel
    /// </summary>
    /// <param name="projectId">ID del proyecto (opcional)</param>
    /// <returns>Array de bytes del archivo Excel</returns>
    Task<byte[]> GenerateTasksExcelReportAsync(int? projectId = null);
}
