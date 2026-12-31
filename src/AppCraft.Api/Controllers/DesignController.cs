using AppCraft.Application;
using AppCraft.Application.Tables;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers;

[Authorize]
[ApiController]
[Route("api")]
public class DesignController(
    ICommandHandler<DeleteDesignCommand, Result<bool>> handler) : ControllerBase
{
    [HttpDelete("tables/{id:guid}")]
    public Task<IActionResult> Table(Guid id, CancellationToken ct) => Delete("table", id, ct);

    [HttpDelete("fields/{id:guid}")]
    public Task<IActionResult> Field(Guid id, CancellationToken ct) => Delete("field", id, ct);

    [HttpDelete("links/{id:guid}")]
    public Task<IActionResult> Link(Guid id, CancellationToken ct) => Delete("link", id, ct);

    private async Task<IActionResult> Delete(string kind, Guid id, CancellationToken ct)
    {
        var result = await handler.Handle(new(User.UserId(), kind, id), ct);

        return result.Error is null ? NoContent() : BadRequest(new { error = result.Error });
    }
}