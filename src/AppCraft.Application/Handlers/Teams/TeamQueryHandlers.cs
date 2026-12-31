namespace AppCraft.Application.Teams;

public class ListTeamsHandler(ITeamReader teams)
    : IQueryHandler<ListTeamsQuery, IEnumerable<TeamItem>>
{
    public Task<IEnumerable<TeamItem>> Handle(ListTeamsQuery query, CancellationToken ct) =>
        teams.Teams(query.UserId, ct);
}

public class ListMembersHandler(ITeamReader teams)
    : IQueryHandler<ListMembersQuery, IEnumerable<MemberItem>>
{
    public Task<IEnumerable<MemberItem>> Handle(ListMembersQuery query, CancellationToken ct) =>
        teams.Members(query.TeamId, query.UserId, ct);
}