namespace AppCraft.Application.Publishing;

public record RecordActionCommand(Guid ProjectId, string TableName, List<string> Fields);