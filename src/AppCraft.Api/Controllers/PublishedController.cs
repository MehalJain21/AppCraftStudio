using System.Text.Json;
using AppCraft.Application;
using AppCraft.Application.Publishing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppCraft.Api.Contracts;

namespace AppCraft.Api.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/published/{projectId:guid}")]
    public class PublishedController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get(Guid projectId,
            [FromServices] IQueryHandler<GetPublishedQuery, PublishedVersion?> handler,
            CancellationToken ct)
        {
            var version = await handler.Handle(new(projectId), ct);

            return version is null
                ? NotFound(new { error = "This app is not published yet." })
                : Ok(new
                {
                    version.Number,
                    snapshot = JsonSerializer.Deserialize<JsonElement>(version.Snapshot)
                });
        }

                [HttpPost("actions")]
        public async Task<IActionResult> Record(Guid projectId, RecordActionRequest body,
            [FromServices] ICommandHandler<RecordActionCommand, Result<bool>> handler,
            CancellationToken ct)
        {
            var command = new RecordActionCommand(projectId, body.TableName, body.Fields);
            var result = await handler.Handle(command, ct);

            return result.Error is null
                ? NoContent()
                : BadRequest(new { error = result.Error });
        }
    }
}

namespace AppCraft.Api.Contracts
{
    public record RecordActionRequest(string TableName, List<string> Fields);
}