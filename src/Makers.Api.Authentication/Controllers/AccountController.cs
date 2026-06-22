using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Makers.Api.Authentication.Application.UseCases.Users.Dtos;
using Makers.Api.Authentication.Application.UseCases.Users.Handlers;
using Makers.Api.Common.Controllers;
using Makers.Api.Common.Utils;

namespace Makers.Api.Authentication.Controllers;

/// <summary>
/// Controlador para la autenticación de usuarios.
/// </summary>
[Route("Api/[controller]")]
public class AccountController : ApiControllerBase
{
    private readonly ILogger<AccountController> _logger;
    private readonly IUserQueryHandler _userQueryHandler;
    private readonly IUserCommandHandler _userCommandHandler;

    /// <summary>
    /// Constructor de la clase AccountController.
    /// </summary>
    /// <param name="loginCommand">Comando para manejar el inicio de sesión.</param>
    /// <param name="logger">Instancia del logger para registrar información.</param>
    /// <param name="userMeQueryHandler">Handler para obtener información del usuario autenticado.</param>
    /// <param name="userCommandHandler">Handler para manejar comandos relacionados con usuarios.</param>
    public AccountController(
        ILogger<AccountController> logger,
        IUserQueryHandler userQueryHandler,
        IUserCommandHandler userCommandHandler)
        => (_logger, _userQueryHandler, _userCommandHandler) =
            (logger, userQueryHandler, userCommandHandler);

    /// <summary>
    /// Obtiene la información del usuario autenticado en formato híbrido con navegación y permisos agrupados.
    /// Formato optimizado para frontends con navegación dinámica y permisos granulares.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelación para la operación asíncrona.</param>
    /// <returns>Información completa del usuario autenticado incluyendo roles, permisos y navegación.</returns>
    /// <response code="200">Retorna la información del usuario autenticado</response>
    /// <response code="401">Usuario no autenticado o token inválido</response>
    /// <response code="404">Usuario no encontrado</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpGet]
    [Route("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserMeResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetMe(CancellationToken cancellationToken)
    {
        _logger.LogInformation("GetMe endpoint called");

        var userIdClaim = User.FindFirst(CustomClaimTypes.UserId)?.Value;
        _logger.LogInformation("User ID claim from token: {UserId}", userIdClaim);

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            _logger.LogWarning("Invalid or missing user ID in token");
            return HandleError(Common.Errors.Error.Unauthorized(
                "User.InvalidToken",
                "No fue posible identificar al usuario autenticado."));
        }

        _logger.LogInformation("Parsed user ID: {UserId}", userId);

        var userMeHybrid = await _userQueryHandler.GetUserMe(userId, cancellationToken);
        if (!userMeHybrid.Success)
        {
            _logger.LogWarning("User not found for GetMe. UserId: {UserId}", userId);
            return HandleError(Common.Errors.Error.NotFound(
                "User.NotFound",
                "No se encontró el usuario autenticado."));
        }

        _logger.LogInformation("Successfully retrieved hybrid user info for user ID: {UserId}", userId);
        return Ok(userMeHybrid);
    }

    /// <summary>
    /// Actualiza los datos personales del usuario autenticado
    /// </summary>
    /// <param name="updateDto">Datos a actualizar del usuario</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Usuario actualizado</returns>
    /// <response code="200">Retorna el usuario actualizado</response>
    /// <response code="401">Usuario no autenticado o token inválido</response>
    /// <response code="404">Usuario no encontrado</response>
    /// <response code="500">Error interno del servidor</response>
    [HttpPut]
    [Route("me/update")]
    [Authorize]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateCurrentUser([FromBody] UpdateCurrentUserDto updateDto, CancellationToken cancellationToken)
    {
        _logger.LogInformation("UpdateCurrentUser endpoint called");

        // Obtener el ID del usuario desde el token JWT
        var userIdClaim = User.FindFirst(CustomClaimTypes.UserId)?.Value;
        _logger.LogInformation("User ID claim from token: {UserId}", userIdClaim);

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            _logger.LogWarning("Invalid or missing user ID in token");
            return HandleError(Common.Errors.Error.Unauthorized(
                "User.InvalidToken",
                "No fue posible identificar al usuario autenticado."));
        }

        _logger.LogInformation("Parsed user ID: {UserId}", userId);

        // Crear el DTO para actualizar el usuario
        var updateUserDto = new UpdateUserDto
        {
            Name = updateDto.Name,
            Email = updateDto.Email,
            Phone = updateDto.Phone,
            Image = updateDto.Image,
            Address = updateDto.Address,
            UserTypeId = updateDto.UserTypeId,
            AdditionalData = updateDto.AdditionalData
        };

        // Llamar al servicio existente de actualización de usuarios
        var result = await _userCommandHandler.UpdateUser(userId, updateUserDto, cancellationToken);

        if (result.IsSuccess)
        {
            _logger.LogInformation("Successfully updated user with ID: {UserId}", userId);
        }

        return HandleResult(result);
    }
}