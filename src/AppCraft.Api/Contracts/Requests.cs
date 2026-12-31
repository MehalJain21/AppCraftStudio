namespace AppCraft.Api.Contracts;

public record CreateProjectRequest(string Name, string? Description, bool IsTemplate);

public record InviteRequest(string Email, string Role);

public record AcceptInviteRequest(string Token);