using AppCraft.Domain;

namespace AppCraft.Application.Tables;

public record CreateLinkCommand(
    Guid UserId, Guid ProjectId, Guid FromTableId, Guid ToTableId, string Type);

public record ListLinksQuery(Guid UserId, Guid ProjectId);

public record LinkItem(Guid Id, string FromTable, string ToTable, string Type);

public interface ILinkReader
{
    Task<IEnumerable<LinkItem>> Links(Guid projectId, Guid userId, CancellationToken ct);
}

public interface ILinkWriter
{
    Task<bool> TablesInProject(Guid projectId, Guid fromId, Guid toId, CancellationToken ct);
    Task<bool> Exists(Guid fromId, Guid toId, CancellationToken ct);
    Task Add(AppLink link, CancellationToken ct);
}