using AppCraft.Application.Teams;
using AppCraft.Domain;
using Microsoft.EntityFrameworkCore;

namespace AppCraft.Infrastructure.Data;

public class TeamWriter(AppDbContext db) : ITeamWriter
{
    public Task<bool> IsOwner(Guid teamId, Guid userId, CancellationToken ct) =>
        db.TeamMembers.AnyAsync(
            m => m.TeamId == teamId && m.UserId == userId && m.Role == "Owner", ct);

    public async Task AddInvite(Invite invite, CancellationToken ct)
    {
        db.Invites.Add(invite);
        await db.SaveChangesAsync(ct);
    }

    public Task<Invite?> FindInvite(string tokenHash, CancellationToken ct) =>
        db.Invites.FirstOrDefaultAsync(i => i.TokenHash == tokenHash, ct);

    public async Task Accept(Invite invite, Guid userId, CancellationToken ct)
    {
        var alreadyMember = await db.TeamMembers.AnyAsync(
            m => m.TeamId == invite.TeamId && m.UserId == userId, ct);

        if (!alreadyMember)
        {
            db.TeamMembers.Add(new TeamMember
            {
                TeamId = invite.TeamId,
                UserId = userId,
                Role = invite.Role
            });
        }

        invite.AcceptedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }
}