using AppCraft.Domain;

namespace AppCraft.Application.Pages;

public record PageItem(Guid Id, string Name);

public record PageDetail(Guid Id, string Name, string Layout);

public interface IPageReader
{
    Task<IEnumerable<PageItem>> Pages(Guid projectId, Guid userId, CancellationToken ct);
    Task<PageDetail?> Page(Guid projectId, Guid pageId, Guid userId, CancellationToken ct);
}

public interface IPageWriter
{
    Task<bool> CanEdit(Guid projectId, Guid userId, CancellationToken ct);
    Task<bool> NameExists(Guid projectId, string name, CancellationToken ct);
    Task Add(AppPage page, CancellationToken ct);
    Task<bool> SaveLayout(Guid projectId, Guid pageId, string layout, CancellationToken ct);
    Task<bool> Delete(Guid projectId, Guid pageId, CancellationToken ct);
}