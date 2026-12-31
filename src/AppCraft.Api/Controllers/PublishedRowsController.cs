using AppCraft.Application;
using AppCraft.Application.Publishing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers;

public record SaveRowRequest(string TableName, Dictionary<string, string> Values);

[AllowAnonymous]
[ApiController]
[Route("api/published/{projectId:guid}/rows")]
public class PublishedRowsController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(Guid projectId, [FromQuery] string tableName,
        [FromServices] IQueryHandler<ListRowsQuery, List<Dictionary<string, string>>> handler,
        CancellationToken ct) =>
        Ok(await handler.Handle(new(projectId, tableName), ct));

    [HttpPost]
    [RequestSizeLimit(20_000)]
    public async Task<IActionResult> Save(Guid projectId, SaveRowRequest body,
        [FromServices] ICommandHandler<SaveRowCommand, Result<bool>> handler,
        CancellationToken ct)
    {
        var result = await handler.Handle(new(projectId, body.TableName, body.Values), ct);

        return result.Error is null
            ? NoContent()
            : BadRequest(new { error = result.Error });
    }
}