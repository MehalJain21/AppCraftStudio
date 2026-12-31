using AppCraft.Api.Contracts;
using AppCraft.Application;
using AppCraft.Application.Tables;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/projects/{projectId:guid}/links")]
    public class LinksController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> List(Guid projectId,
            [FromServices] IQueryHandler<ListLinksQuery, IEnumerable<LinkItem>> handler,
            CancellationToken ct) =>
            Ok(await handler.Handle(new(User.UserId(), projectId), ct));

        [HttpPost]
        public async Task<IActionResult> Create(Guid projectId, CreateLinkRequest body,
            [FromServices] ICommandHandler<CreateLinkCommand, Result<Guid>> handler,
            CancellationToken ct)
        {
            var command = new CreateLinkCommand(User.UserId(), projectId,
                body.FromTableId, body.ToTableId, body.Type);
            var result = await handler.Handle(command, ct);

            return result.Error is null
                ? Ok(new { id = result.Value })
                : BadRequest(new { error = result.Error });
        }
    }
}

namespace AppCraft.Api.Contracts
{
    public record CreateLinkRequest(Guid FromTableId, Guid ToTableId, string Type);
}