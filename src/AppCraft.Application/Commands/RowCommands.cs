namespace AppCraft.Application.Publishing;

public record SaveRowCommand(Guid ProjectId, string TableName, Dictionary<string, string> Values);