using AppCraft.Domain;

namespace AppCraft.Application.Publishing;

public interface IRowStore
{
    Task<int> Count(Guid projectId, CancellationToken ct);
    Task Add(AppRow row, CancellationToken ct);
    Task<List<AppRow>> List(Guid projectId, string tableName, CancellationToken ct);
}