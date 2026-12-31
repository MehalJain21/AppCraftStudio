namespace AppCraft.Application.Teams;

public record InviteMemberCommand(Guid UserId, Guid TeamId, string Email, string Role);

public record AcceptInviteCommand(Guid UserId, string Email, string Token);