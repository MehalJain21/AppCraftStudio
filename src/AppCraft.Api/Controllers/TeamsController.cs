using System.Security.Claims;
using AppCraft.Api.Contracts;
using AppCraft.Application;
using AppCraft.Application.Teams;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers;

[Authorize]
[ApiController]
[Route("api")]
public class TeamsController : ControllerBase
{
    [HttpGet("teams")]
    public async Task<IActionResult> List(
        [FromServices] IQueryHandler<ListTeamsQuery, IEnumerable<TeamItem>> handler,
        CancellationToken ct) =>
        Ok(await handler.Handle(new(User.UserId()), ct));

    [HttpGet("teams/{teamId:guid}/members")]
    public async Task<IActionResult> Members(Guid teamId,
        [FromServices] IQueryHandler<ListMembersQuery, IEnumerable<MemberItem>> handler,
        CancellationToken ct) =>
        Ok(await handler.Handle(new(teamId, User.UserId()), ct));

    [HttpPost("teams/{teamId:guid}/invites")]
    public async Task<IActionResult> Invite(Guid teamId, InviteRequest body,
        [FromServices] ICommandHandler<InviteMemberCommand, Result<string>> handler,
        CancellationToken ct)
    {
        var command = new InviteMemberCommand(User.UserId(), teamId, body.Email, body.Role);
        var result = await handler.Handle(command, ct);

        return result.Error is null
            ? Ok(new { token = result.Value })
            : BadRequest(new { error = result.Error });
    }

    [HttpPost("invites/accept")]
    public async Task<IActionResult> Accept(AcceptInviteRequest body,
        [FromServices] ICommandHandler<AcceptInviteCommand, Result<bool>> handler,
        CancellationToken ct)
    {
        var command = new AcceptInviteCommand(
            User.UserId(), User.FindFirstValue("email")!, body.Token);
        var result = await handler.Handle(command, ct);

        return result.Error is null ? NoContent() : BadRequest(new { error = result.Error });
    }
}