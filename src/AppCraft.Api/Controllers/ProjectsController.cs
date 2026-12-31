using AppCraft.Api.Contracts;
using AppCraft.Application;
using AppCraft.Application.Projects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromServices] IQueryHandler<ListProjectsQuery, IEnumerable<ProjectItem>> handler,
        CancellationToken ct, bool templates = false) =>
        Ok(await handler.Handle(new(User.UserId(), templates), ct));

    [HttpPost]
    public async Task<IActionResult> Create(CreateProjectRequest body,
        [FromServices] ICommandHandler<CreateProjectCommand, Result<Guid?>> handler,
        CancellationToken ct)
    {
        var command = new CreateProjectCommand(
            User.UserId(), body.Name, body.Description, body.IsTemplate);
        var result = await handler.Handle(command, ct);

        return result.Error is null
            ? Ok(new { id = result.Value })
            : BadRequest(new { error = result.Error });
    }

    [HttpPost("{id:guid}/copy")]
    public async Task<IActionResult> Copy(Guid id,
        [FromServices] ICommandHandler<CopyProjectCommand, Result<Guid?>> handler,
        CancellationToken ct)
    {
        var result = await handler.Handle(new(User.UserId(), id), ct);

        return result.Error is null
            ? Ok(new { id = result.Value })
            : NotFound(new { error = result.Error });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id,
        [FromServices] ICommandHandler<DeleteProjectCommand, bool> handler,
        CancellationToken ct) =>
        await handler.Handle(new(User.UserId(), id), ct) ? NoContent() : NotFound();
}