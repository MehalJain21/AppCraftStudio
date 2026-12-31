namespace AppCraft.Application.Tables;

public interface IDesignRemover
{
    Task<bool> Remove(string kind, Guid id, Guid userId, CancellationToken ct);
}