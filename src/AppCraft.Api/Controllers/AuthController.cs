using System.Security.Claims;
using AppCraft.Application;
using AppCraft.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers;

[ApiController]
[Route("api")]
public class AuthController : ControllerBase
{
    [HttpPost("auth/register")]
    public async Task<IActionResult> Register(RegisterCommand command,
        [FromServices] ICommandHandler<RegisterCommand, Result<AuthResponse>> handler,
        CancellationToken ct)
    {
        var result = await handler.Handle(command, ct);
        return result.Error is null ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [HttpPost("auth/login")]
    public async Task<IActionResult> Login(LoginCommand command,
        [FromServices] ICommandHandler<LoginCommand, Result<AuthResponse>> handler,
        CancellationToken ct)
    {
        var result = await handler.Handle(command, ct);
        return result.Error is null ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new
    {
        id = User.FindFirstValue("sub"),
        name = User.FindFirstValue("name"),
        email = User.FindFirstValue("email")
    });
}