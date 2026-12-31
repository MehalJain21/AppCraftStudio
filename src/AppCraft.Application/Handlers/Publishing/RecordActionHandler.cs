using System.Text.Json;
using AppCraft.Domain;

namespace AppCraft.Application.Publishing;

public class RecordActionHandler(IVersionReader versions, IActionStore actions)
    : ICommandHandler<RecordActionCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(RecordActionCommand command, CancellationToken ct)
    {
        var (projectId, tableName, fields) = command;

        // anyone can call this, so limit what we accept
        if (string.IsNullOrWhiteSpace(tableName) || tableName.Length > 50
            || fields is null || fields.Count > 100
            || fields.Any(f => f is null || f.Length > 50))
            return new(default, "Invalid action.");

        var version = await versions.Latest(projectId, ct);

        if (version is null)
            return new(default, "This app is not published.");
        if (await actions.Count(projectId, ct) >= 500)
            return new(true);

        await actions.Add(new AppAction
        {
            ProjectId = projectId,
            VersionNumber = version.Number,
            TableName = tableName,
            Fields = JsonSerializer.Serialize(fields)
        }, ct);

        return new(true);
    }
}