namespace AppCraft.Application.Publishing;

public record PublishCommand(Guid UserId, Guid ProjectId, Func<string, Task> Log, bool Force = false);