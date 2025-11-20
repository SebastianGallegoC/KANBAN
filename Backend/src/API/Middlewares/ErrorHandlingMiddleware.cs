/**
 * ErrorHandlingMiddleware.cs
 * Middleware global para manejo de excepciones
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using System.Net;
using System.Text.Json;
using KanbanSystem.Application.DTOs.Common;

namespace KanbanSystem.API.Middlewares;

/// <summary>
/// Middleware para capturar y manejar excepciones de forma centralizada
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Se produjo una excepción no controlada");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError;
        var message = "Ocurrió un error interno en el servidor";
        List<string>? errors = null;

        switch (exception)
        {
            case UnauthorizedAccessException:
                code = HttpStatusCode.Unauthorized;
                message = exception.Message;
                break;
            case KeyNotFoundException:
                code = HttpStatusCode.NotFound;
                message = exception.Message;
                break;
            case ArgumentException:
            case InvalidOperationException:
                code = HttpStatusCode.BadRequest;
                message = exception.Message;
                break;
            case FluentValidation.ValidationException validationException:
                code = HttpStatusCode.BadRequest;
                message = "Error de validación";
                errors = validationException.Errors.Select(e => e.ErrorMessage).ToList();
                break;
        }

        var response = ApiResponse<object>.ErrorResponse(message, errors, (int)code);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)code;

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var result = JsonSerializer.Serialize(response, options);

        return context.Response.WriteAsync(result);
    }
}
