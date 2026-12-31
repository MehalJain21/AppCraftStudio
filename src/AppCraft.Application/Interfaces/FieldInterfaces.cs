using AppCraft.Domain;

namespace AppCraft.Application.Tables;

public record FieldItem(
    Guid Id, string Name, string Type, bool IsRequired, bool IsUnique, int? MaxLength);

public interface IFieldReader
{
    Task<IEnumerable<FieldItem>> Fields(Guid tableId, Guid userId, CancellationToken ct);
}

public interface IFieldWriter
{
    Task<bool> CanEdit(Guid tableId, Guid userId, CancellationToken ct);
    Task<bool> NameExists(Guid tableId, string name, CancellationToken ct);
    Task Add(AppField field, CancellationToken ct);
}