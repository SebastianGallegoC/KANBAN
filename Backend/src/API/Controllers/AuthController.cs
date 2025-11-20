/**
 * AuthController.cs
 * Controlador para autenticación y autorización
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using KanbanSystem.Application.DTOs.Auth;
using KanbanSystem.Application.DTOs.Common;
using KanbanSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanbanSystem.API.Controllers;

/// <summary>
/// Controlador para operaciones de autenticación
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Autentica un usuario y devuelve tokens JWT
    /// </summary>
    /// <param name="loginRequest">Credenciales de login</param>
    /// <returns>Tokens de acceso y refresh</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
    {
        try
        {
            var result = await _authService.LoginAsync(loginRequest);
            _logger.LogInformation("Usuario {Username} autenticado exitosamente", loginRequest.Username);
            return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(result, "Login exitoso"));
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Intento de login fallido para usuario {Username}", loginRequest.Username);
            return Unauthorized(ApiResponse<object>.ErrorResponse(ex.Message, null, 401));
        }
    }

    /// <summary>
    /// Renueva el token de acceso usando el refresh token
    /// </summary>
    /// <param name="request">Tokens actuales</param>
    /// <returns>Nuevos tokens</returns>
    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
    {
        try
        {
            var result = await _authService.RefreshTokenAsync(request);
            return Ok(ApiResponse<LoginResponseDto>.SuccessResponse(result, "Token renovado exitosamente"));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ApiResponse<object>.ErrorResponse(ex.Message, null, 401));
        }
    }

    /// <summary>
    /// Cierra sesión invalidando el refresh token
    /// </summary>
    /// <param name="userId">ID del usuario</param>
    /// <returns>Confirmación de logout</returns>
    [HttpPost("logout/{userId}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Logout(int userId)
    {
        await _authService.LogoutAsync(userId);
        _logger.LogInformation("Usuario {UserId} cerró sesión", userId);
        return Ok(ApiResponse<object>.SuccessResponse(null, "Logout exitoso"));
    }
}
