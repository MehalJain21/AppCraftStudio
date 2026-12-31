using AppCraft.Domain;

namespace AppCraft.Application.Tables;

public record TableItem(Guid Id, string Name, int FieldCount);

public interface ITableReader
{
    Task<IEnumerable<TableItem>> Tables(Guid projectId, Guid userId, CancellationToken ct);
}

public interface ITableWriter
{
    Task<bool> CanEdit(Guid projectId, Guid userId, CancellationToken ct);
    Task<bool> NameExists(Guid projectId, string name, CancellationToken ct);
    Task Add(AppTable table, CancellationToken ct);
}