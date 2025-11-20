/**
 * ReportsController.cs
 * Controlador para exportación de reportes PDF y Excel
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using KanbanSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanbanSystem.API.Controllers;

/// <summary>
/// Controlador para generación y exportación de reportes
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(IReportService reportService, ILogger<ReportsController> logger)
    {
        _reportService = reportService;
        _logger = logger;
    }

    /// <summary>
    /// Genera y descarga reporte de tareas en formato PDF
    /// </summary>
    /// <param name="projectId">ID del proyecto (opcional)</param>
    /// <returns>Archivo PDF</returns>
    [HttpGet("tasks/pdf")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportTasksToPdf([FromQuery] int? projectId = null)
    {
        _logger.LogInformation("Generando reporte PDF de tareas. Proyecto: {ProjectId}", projectId);
        var pdfBytes = await _reportService.GenerateTasksPdfReportAsync(projectId);
        
        var fileName = $"ReporteTareas_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
        return File(pdfBytes, "application/pdf", fileName);
    }

    /// <summary>
    /// Genera y descarga reporte de tareas en formato Excel
    /// </summary>
    /// <param name="projectId">ID del proyecto (opcional)</param>
    /// <returns>Archivo Excel</returns>
    [HttpGet("tasks/excel")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportTasksToExcel([FromQuery] int? projectId = null)
    {
        _logger.LogInformation("Generando reporte Excel de tareas. Proyecto: {ProjectId}", projectId);
        var excelBytes = await _reportService.GenerateTasksExcelReportAsync(projectId);
        
        var fileName = $"ReporteTareas_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }
}
