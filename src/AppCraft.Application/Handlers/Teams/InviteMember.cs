using AppCraft.Domain;

namespace AppCraft.Application.Teams;
public class InviteMemberHandler(ITeamWriter teams)
    : ICommandHandler<InviteMemberCommand, Result<string>>
{
    public async Task<Result<string>> Handle(InviteMemberCommand command, CancellationToken ct)
    {
        var email = command.Email?.Trim().ToLowerInvariant() ?? "";

        if (!email.Contains('@')) return new(null, "Enter a valid email.");
        if (command.Role is not ("Editor" or "Viewer"))
            return new(null, "Role must be Editor or Viewer.");
        if (!await teams.IsOwner(command.TeamId, command.UserId, ct))
            return new(null, "Only the team owner can invite people.");

        var token = InviteToken.Create();

        await teams.AddInvite(new Invite
        {
            TeamId = command.TeamId,
            Email = email,
            Role = command.Role,
            TokenHash = InviteToken.Hash(token),
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        }, ct);

        return new(token);
    }
}