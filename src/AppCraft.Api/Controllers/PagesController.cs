using System.Text.Json;
using AppCraft.Api.Contracts;
using AppCraft.Application;
using AppCraft.Application.Pages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/projects/{projectId:guid}/pages")]
    public class PagesController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> List(Guid projectId,
            [FromServices] IQueryHandler<ListPagesQuery, IEnumerable<PageItem>> handler,
            CancellationToken ct) =>
            Ok(await handler.Handle(new(User.UserId(), projectId), ct));

        [HttpGet("{pageId:guid}")]
        public async Task<IActionResult> Get(Guid projectId, Guid pageId,
            [FromServices] IQueryHandler<GetPageQuery, PageDetail?> handler,
            CancellationToken ct)
        {
            var page = await handler.Handle(new(User.UserId(), projectId, pageId), ct);

            return page is null
                ? NotFound()
                : Ok(new
                {
                    page.Id,
                    page.Name,
                    layout = JsonSerializer.Deserialize<JsonElement>(page.Layout)
                });
        }

        [HttpPost]
        public async Task<IActionResult> Create(Guid projectId, CreatePageRequest body,
            [FromServices] ICommandHandler<CreatePageCommand, Result<Guid>> handler,
            CancellationToken ct)
        {
            var command = new CreatePageCommand(User.UserId(), projectId, body.Name);
            var result = await handler.Handle(command, ct);

            return result.Error is null
                ? Ok(new { id = result.Value })
                : BadRequest(new { error = result.Error });
        }

        [HttpPut("{pageId:guid}/layout")]
        public async Task<IActionResult> SaveLayout(Guid projectId, Guid pageId, SaveLayoutRequest body,
            [FromServices] ICommandHandler<SaveLayoutCommand, Result<bool>> handler,
            CancellationToken ct)
        {
            var command = new SaveLayoutCommand(User.UserId(), projectId, pageId, body.Layout);
            var result = await handler.Handle(command, ct);

            return result.Error is null
                ? NoContent()
                : BadRequest(new { error = result.Error });
        }

        [HttpDelete("{pageId:guid}")]
        public async Task<IActionResult> Delete(Guid projectId, Guid pageId,
            [FromServices] ICommandHandler<DeletePageCommand, Result<bool>> handler,
            CancellationToken ct)
        {
            var command = new DeletePageCommand(User.UserId(), projectId, pageId);
            var result = await handler.Handle(command, ct);

            return result.Error is null
                ? NoContent()
                : BadRequest(new { error = result.Error });
        }
    }
}

namespace AppCraft.Api.Contracts
{
    public record CreatePageRequest(string Name);

    public record SaveLayoutRequest(JsonElement Layout);
}