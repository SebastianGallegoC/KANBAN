/**
 * ReportService.cs
 * Servicio para generación de reportes PDF y Excel
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using ClosedXML.Excel;
using KanbanSystem.Application.Interfaces;
using KanbanSystem.Core.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace KanbanSystem.Application.Services;

/// <summary>
/// Implementación del servicio de reportes
/// </summary>
public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<byte[]> GenerateTasksPdfReportAsync(int? projectId = null)
    {
        var tasks = projectId.HasValue
            ? await _unitOfWork.Tasks.FindAsync(t => t.ProjectId == projectId.Value)
            : await _unitOfWork.Tasks.GetAllAsync();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header()
                    .Text("Reporte de Tareas Kanban")
                    .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Column(x =>
                    {
                        x.Spacing(20);

                        x.Item().Text($"Fecha de generación: {DateTime.Now:dd/MM/yyyy HH:mm}");

                        x.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(5);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("ID");
                                header.Cell().Element(CellStyle).Text("Título");
                                header.Cell().Element(CellStyle).Text("Estado");
                                header.Cell().Element(CellStyle).Text("Prioridad");
                                header.Cell().Element(CellStyle).Text("Fecha Límite");

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.DefaultTextStyle(x => x.SemiBold())
                                        .PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                                }
                            });

                            foreach (var task in tasks)
                            {
                                table.Cell().Element(CellStyle).Text(task.Id.ToString());
                                table.Cell().Element(CellStyle).Text(task.Title);
                                table.Cell().Element(CellStyle).Text(task.Status.ToString());
                                table.Cell().Element(CellStyle).Text(task.Priority.ToString());
                                table.Cell().Element(CellStyle).Text(task.DueDate?.ToString("dd/MM/yyyy") ?? "N/A");

                                static IContainer CellStyle(IContainer container)
                                {
                                    return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2)
                                        .PaddingVertical(5);
                                }
                            }
                        });
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                    });
            });
        });

        return document.GeneratePdf();
    }

    public async Task<byte[]> GenerateTasksExcelReportAsync(int? projectId = null)
    {
        var tasks = projectId.HasValue
            ? await _unitOfWork.Tasks.FindAsync(t => t.ProjectId == projectId.Value)
            : await _unitOfWork.Tasks.GetAllAsync();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Tareas");

        // Encabezados
        worksheet.Cell(1, 1).Value = "ID";
        worksheet.Cell(1, 2).Value = "Título";
        worksheet.Cell(1, 3).Value = "Descripción";
        worksheet.Cell(1, 4).Value = "Estado";
        worksheet.Cell(1, 5).Value = "Prioridad";
        worksheet.Cell(1, 6).Value = "Fecha Límite";
        worksheet.Cell(1, 7).Value = "Fecha Creación";

        // Estilo de encabezados
        var headerRange = worksheet.Range(1, 1, 1, 7);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Datos
        int row = 2;
        foreach (var task in tasks)
        {
            worksheet.Cell(row, 1).Value = task.Id;
            worksheet.Cell(row, 2).Value = task.Title;
            worksheet.Cell(row, 3).Value = task.Description;
            worksheet.Cell(row, 4).Value = task.Status.ToString();
            worksheet.Cell(row, 5).Value = task.Priority.ToString();
            worksheet.Cell(row, 6).Value = task.DueDate?.ToString("dd/MM/yyyy") ?? "N/A";
            worksheet.Cell(row, 7).Value = task.CreatedAt.ToString("dd/MM/yyyy");
            row++;
        }

        // Ajustar columnas
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
