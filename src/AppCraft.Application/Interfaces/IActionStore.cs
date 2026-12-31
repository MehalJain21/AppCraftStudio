using AppCraft.Domain;

namespace AppCraft.Application.Publishing;

public record Problem(string Table, string Message, string Fix, int Actions);

public record RehearsalReport(int Total, int Failed, List<Problem> Problems);

public interface IActionStore
{
    Task<int> Count(Guid projectId, CancellationToken ct);
    Task Add(AppAction action, CancellationToken ct);
    Task<List<AppAction>> List(Guid projectId, CancellationToken ct);
}