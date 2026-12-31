using AppCraft.Api.Contracts;
using AppCraft.Application;
using AppCraft.Application.Tables;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/tables/{tableId:guid}/fields")]
    public class FieldsController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> List(Guid tableId,
            [FromServices] IQueryHandler<ListFieldsQuery, IEnumerable<FieldItem>> handler,
            CancellationToken ct) =>
            Ok(await handler.Handle(new(User.UserId(), tableId), ct));

        [HttpPost]
        public async Task<IActionResult> Create(Guid tableId, CreateFieldRequest body,
            [FromServices] ICommandHandler<CreateFieldCommand, Result<Guid>> handler,
            CancellationToken ct)
        {
            var command = new CreateFieldCommand(User.UserId(), tableId,
                body.Name, body.Type, body.IsRequired, body.IsUnique, body.MaxLength);
            var result = await handler.Handle(command, ct);

            return result.Error is null
                ? Ok(new { id = result.Value })
                : BadRequest(new { error = result.Error });
        }
    }
}

namespace AppCraft.Api.Contracts
{
    public record CreateFieldRequest(
        string Name, string Type, bool IsRequired, bool IsUnique, int? MaxLength);
}