namespace AppCraft.Application.Teams;

public record ListTeamsQuery(Guid UserId);

public record ListMembersQuery(Guid TeamId, Guid UserId);