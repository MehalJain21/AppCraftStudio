using AppCraft.Application;
using AppCraft.Application.Testing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/projects/{projectId:guid}/tests")]
    public class TestsController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Run(Guid projectId,
            [FromServices] ICommandHandler<RunTestsCommand, Result<TestReport>> handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(new(User.UserId(), projectId), ct);

            return result.Error is null
                ? Ok(result.Value)
                : BadRequest(new { error = result.Error });
        }
    }
}