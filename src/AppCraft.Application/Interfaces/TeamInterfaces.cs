using AppCraft.Domain;

namespace AppCraft.Application.Teams;

public record TeamItem(Guid Id, string Name, string Role);

public record MemberItem(string Name, string Email, string Role);

public interface ITeamReader
{
    Task<IEnumerable<TeamItem>> Teams(Guid userId, CancellationToken ct);
    Task<IEnumerable<MemberItem>> Members(Guid teamId, Guid userId, CancellationToken ct);
}

public interface ITeamWriter
{
    Task<bool> IsOwner(Guid teamId, Guid userId, CancellationToken ct);
    Task AddInvite(Invite invite, CancellationToken ct);
    Task<Invite?> FindInvite(string tokenHash, CancellationToken ct);
    Task Accept(Invite invite, Guid userId, CancellationToken ct);
}