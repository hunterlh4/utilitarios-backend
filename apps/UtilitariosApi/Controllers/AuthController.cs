using MediatR;
using Microsoft.AspNetCore.Mvc;
using UtilitariosApi.Shared.Extensions;
using UtilitariosCore.Application.Features.Auth.Actions;
using UtilitariosCore.Application.Features.Auth.Dtos;

namespace UtilitariosApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(ISender sender) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginDto>> Login([FromBody] LoginCommand command)
    {
        var response = await sender.Send(command);
        return response.ToActionResult();
    }

    [HttpGet("me")]
    public async Task<ActionResult<AuthMeDto>> Me()
    {
        var response = await sender.Send(new AuthMeQuery());
        return response.ToActionResult();
    }

    // Endpoint temporal para generar hash de contraseña
    [HttpPost("hash-password")]
    public IActionResult HashPassword([FromBody] HashPasswordRequest request)
    {
        var hash = UtilitariosCore.Shared.Utils.PasswordUtil.HashPassword(request.Password);
        return Ok(new { password = request.Password, hash = hash });
    }
}

public record HashPasswordRequest
{
    public string Password { get; init; } = string.Empty;
}
