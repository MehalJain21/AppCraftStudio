using AppCraft.Api.Contracts;
using AppCraft.Application;
using AppCraft.Application.Tables;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/projects/{projectId:guid}/tables")]
    public class TablesController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> List(Guid projectId,
            [FromServices] IQueryHandler<ListTablesQuery, IEnumerable<TableItem>> handler,
            CancellationToken ct) =>
            Ok(await handler.Handle(new(User.UserId(), projectId), ct));

        [HttpPost]
        public async Task<IActionResult> Create(Guid projectId, CreateTableRequest body,
            [FromServices] ICommandHandler<CreateTableCommand, Result<Guid>> handler,
            CancellationToken ct)
        {
            var command = new CreateTableCommand(User.UserId(), projectId, body.Name);
            var result = await handler.Handle(command, ct);

            return result.Error is null
                ? Ok(new { id = result.Value })
                : BadRequest(new { error = result.Error });
        }
    }
}

namespace AppCraft.Api.Contracts
{
    public record CreateTableRequest(string Name);
}