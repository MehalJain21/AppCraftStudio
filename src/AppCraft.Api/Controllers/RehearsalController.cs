using AppCraft.Application;
using AppCraft.Application.Publishing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/projects/{projectId:guid}/rehearsal")]
    public class RehearsalController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Run(Guid projectId,
            [FromServices] IQueryHandler<RehearsalQuery, Result<RehearsalReport>> handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(new(User.UserId(), projectId), ct);

            return result.Error is null
                ? Ok(result.Value)
                : BadRequest(new { error = result.Error });
        }
    }
}