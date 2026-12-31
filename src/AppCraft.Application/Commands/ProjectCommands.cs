namespace AppCraft.Application.Projects;

public record CreateProjectCommand(Guid UserId, string Name, string? Description, bool IsTemplate);

public record CopyProjectCommand(Guid UserId, Guid ProjectId);

public record DeleteProjectCommand(Guid UserId, Guid ProjectId);