namespace AppCraft.Application.Publishing;

public record RestoreVersionCommand(Guid UserId, Guid ProjectId, int Number);