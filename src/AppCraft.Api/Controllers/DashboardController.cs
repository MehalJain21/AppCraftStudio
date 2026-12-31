using System.Security.Claims;
using AppCraft.Application.Publishing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects/{projectId:guid}/dashboard")]
public class DashboardController(DashboardHandler handler) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(Guid projectId, CancellationToken ct)
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        var data = await handler.Handle(new DashboardQuery(Guid.Parse(id!), projectId), ct);

        return data is null
            ? NotFound(new { error = "You cannot see this project." })
            : Ok(data);
    }
}