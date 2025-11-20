/**
 * IAuthService.cs
 * Interfaz para servicios de autenticación
 * Autor: Sistema Kanban
 * Fecha: 19/11/2025
 */

using KanbanSystem.Application.DTOs.Auth;

namespace KanbanSystem.Application.Interfaces;

/// <summary>
/// Interfaz para servicios de autenticación y autorización
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Autentica un usuario y genera tokens JWT
    /// </summary>
    /// <param name="loginRequest">Credenciales de login</param>
    /// <returns>Respuesta con tokens y datos del usuario</returns>
    Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequest);

    /// <summary>
    /// Renueva el token de acceso usando el refresh token
    /// </summary>
    /// <param name="request">Tokens actuales</param>
    /// <returns>Nueva respuesta con tokens renovados</returns>
    Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request);

    /// <summary>
    /// Invalida el refresh token del usuario (logout)
    /// </summary>
    /// <param name="userId">ID del usuario</param>
    Task LogoutAsync(int userId);

    /// <summary>
    /// Genera hash de contraseña con salt
    /// </summary>
    /// <param name="password">Contraseña en texto plano</param>
    /// <param name="passwordHash">Hash generado</param>
    /// <param name="passwordSalt">Salt generado</param>
    void CreatePasswordHash(string password, out string passwordHash, out string passwordSalt);

    /// <summary>
    /// Verifica si una contraseña coincide con el hash almacenado
    /// </summary>
    /// <param name="password">Contraseña a verificar</param>
    /// <param name="storedHash">Hash almacenado</param>
    /// <param name="storedSalt">Salt almacenado</param>
    /// <returns>True si la contraseña es correcta</returns>
    bool VerifyPasswordHash(string password, string storedHash, string storedSalt);
}
