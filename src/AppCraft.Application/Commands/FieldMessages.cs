namespace AppCraft.Application.Tables;

public record CreateFieldCommand(
    Guid UserId, Guid TableId, string Name, string Type,
    bool IsRequired, bool IsUnique, int? MaxLength);

public record ListFieldsQuery(Guid UserId, Guid TableId);