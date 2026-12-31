namespace AppCraft.Application.Teams;

public class AcceptInviteHandler(ITeamWriter teams)
    : ICommandHandler<AcceptInviteCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(AcceptInviteCommand command, CancellationToken ct)
    {
        var invite = await teams.FindInvite(InviteToken.Hash(command.Token ?? ""), ct);

        if (invite is null || invite.AcceptedAt is not null || invite.ExpiresAt < DateTime.UtcNow)
            return new(false, "This invite is not valid any more.");

        if (invite.Email != command.Email)
            return new(false, "This invite is for a different email.");

        await teams.Accept(invite, command.UserId, ct);
        return new(true);
    }
}