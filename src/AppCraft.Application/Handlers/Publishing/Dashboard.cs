namespace AppCraft.Application.Publishing;

public record DashboardQuery(Guid UserId, Guid ProjectId);

public record DayCount(string Day, long Actions);
public record TableCount(string TableName, long Actions);
public record Activity(string Text, DateTime CreatedAt);
public record Failure(string Message, DateTime CreatedAt);
public record Dashboard(List<DayCount> Days, List<TableCount> Tables, List<Activity> Recent, List<Failure> Errors);

public interface IDashboardReader
{
    Task<Dashboard> Read(Guid projectId, CancellationToken ct);
}