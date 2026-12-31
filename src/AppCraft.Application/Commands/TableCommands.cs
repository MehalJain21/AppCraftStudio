namespace AppCraft.Application.Tables;

public record CreateTableCommand(Guid UserId, Guid ProjectId, string Name);