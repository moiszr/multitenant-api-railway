using Api.Models;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System.Security.Claims;

namespace Api.Controllers;

[ApiController]
[Route("")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("Login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest model, CancellationToken cancellationToken)
    {
        try
        {
            var loginResult = await _authService.LoginAsync(model.Username, model.Password, cancellationToken);
            if (loginResult is null)
            {
                return Unauthorized("Usuario o contraseña inválidos");
            }

            var response = new UserLoginResponse
            {
                Name = loginResult.Name,
                Email = loginResult.Email,
                Tenants = loginResult.Tenants
                    .Select(t => new TenantDto { TenantId = t.TenantId, TenantName = t.TenantName })
                    .ToList(),
                Token = new TokenDto { Token = loginResult.Token }
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error en Login");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    [HttpPost("CambioDeClave")]
    [Authorize]
    public async Task<IActionResult> CambioDeClave([FromBody] ChangePasswordRequest model, CancellationToken cancellationToken)
    {
        var username = string.IsNullOrWhiteSpace(model.Username)
            ? User.FindFirstValue(ClaimTypes.Name)
            : model.Username;

        if (string.IsNullOrWhiteSpace(username))
        {
            return BadRequest("No se pudo identificar el usuario.");
        }

        if (!int.TryParse(User.FindFirstValue("tenantId"), out var tenantId))
        {
            return Unauthorized("Token inválido: tenantId no encontrado.");
        }

        var changed = await _authService.ChangePasswordAsync(
            username,
            model.CurrentPassword,
            model.NewPassword,
            tenantId,
            cancellationToken);

        if (!changed)
        {
            return BadRequest("La contraseña actual no es correcta.");
        }

        return Ok(new VWModelResponse<object>
        {
            Success = true,
            Message = "Clave actualizada correctamente."
        });
    }

    [HttpPost("OlvideMiClave")]
    [AllowAnonymous]
    public async Task<IActionResult> OlvideMiClave([FromBody] ForgotPasswordRequest model, CancellationToken cancellationToken)
    {
        var resetCode = await _authService.ForgotPasswordAsync(model.UsernameOrEmail, cancellationToken);

        Log.Information(
            "Solicitud de OlvideMiClave para {UsernameOrEmail}. Codigo generado: {ResetCode}",
            model.UsernameOrEmail,
            resetCode);

        return Ok(new VWModelResponse<object>
        {
            Success = true,
            Message = "Solicitud registrada. Revisa tu correo (simulado).",
            Data = new { ResetCode = resetCode }
        });
    }
}
