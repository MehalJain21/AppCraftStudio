namespace AppCraft.Application.Tables;

public record DeleteDesignCommand(Guid UserId, string Kind, Guid Id);