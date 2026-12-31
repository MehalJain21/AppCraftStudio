namespace AppCraft.Application.Publishing;

public interface IVersionStore
{
    Task<int> Add(Guid projectId, string snapshot, CancellationToken ct);
}

public record PublishedVersion(int Number, string Snapshot);

public record VersionRow(int Number, DateTime CreatedAt, string Snapshot);

public record VersionItem(int Number, DateTime CreatedAt, List<string> Changes);

public record History(List<string> Unpublished, List<VersionItem> Versions);

public interface IVersionReader
{
    Task<PublishedVersion?> Latest(Guid projectId, CancellationToken ct);
    Task<PublishedVersion?> Version(Guid projectId, int number, CancellationToken ct);
    Task<List<VersionRow>> All(Guid projectId, CancellationToken ct);
}