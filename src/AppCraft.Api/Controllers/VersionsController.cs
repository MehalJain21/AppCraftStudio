using AppCraft.Application;
using AppCraft.Application.Publishing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/projects/{projectId:guid}/versions")]
    public class VersionsController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> List(Guid projectId,
            [FromServices] IQueryHandler<HistoryQuery, Result<History>> handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(new(User.UserId(), projectId), ct);

            return result.Error is null
                ? Ok(result.Value)
                : BadRequest(new { error = result.Error });
        }

        [HttpPost("{number:int}/restore")]
        public async Task<IActionResult> Restore(Guid projectId, int number,
            [FromServices] ICommandHandler<RestoreVersionCommand, Result<int>> handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(new(User.UserId(), projectId, number), ct);

            return result.Error is null
                ? Ok(new { number = result.Value })
                : BadRequest(new { error = result.Error });
        }
    }
}