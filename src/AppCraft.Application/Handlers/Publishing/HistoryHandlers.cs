using System.Text.Json;
using System.Text.Json.Nodes;
using AppCraft.Application.Code;
using AppCraft.Application.Pages;

namespace AppCraft.Application.Publishing;

public class HistoryHandler(
    IPageWriter access,
    IPageReader pages,
    IDesignReader design,
    IVersionReader versions)
    : IQueryHandler<HistoryQuery, Result<History>>
{
    public async Task<Result<History>> Handle(HistoryQuery query, CancellationToken ct)
    {
        var (userId, projectId) = query;

        if (!await access.CanEdit(projectId, userId, ct))
            return new(default, "You cannot see this project.");

        // the design as it is right now
        var tables = (await design.Read(projectId, userId, ct))
            .Select(t => new OldTable(t.Name, t.Fields
                .Select(f => new OldField(f.Name, f.Type, f.IsRequired, f.MaxLength))
                .ToList()))
            .ToList();

        var currentPages = new List<SavedPage>();

        foreach (var item in await pages.Pages(projectId, userId, ct))
        {
            var page = await pages.Page(projectId, item.Id, userId, ct);
            if (page is not null)
                currentPages.Add(new(page.Id, page.Name, JsonNode.Parse(page.Layout)));
        }

        var rows = await versions.All(projectId, ct); // newest first
        var apps = rows
            .Select(r => JsonSerializer.Deserialize<SavedApp>(r.Snapshot, JsonSerializerOptions.Web)!)
            .ToList();

        var items = rows.Select((row, i) => new VersionItem(
            row.Number,
            row.CreatedAt,
            i == rows.Count - 1 ? ["First version"] : VersionDiff.Compare(apps[i + 1], apps[i])))
            .ToList();

        var unpublished = apps.Count == 0
            ? []
            : VersionDiff.Compare(apps[0], new SavedApp(currentPages, tables));

        return new(new History(unpublished, items));
    }
}

public class RestoreVersionHandler(IPageWriter access, IVersionReader reader, IVersionStore store)
    : ICommandHandler<RestoreVersionCommand, Result<int>>
{
    public async Task<Result<int>> Handle(RestoreVersionCommand command, CancellationToken ct)
    {
        if (!await access.CanEdit(command.ProjectId, command.UserId, ct))
            return new(default, "You cannot edit this project.");

        var version = await reader.Version(command.ProjectId, command.Number, ct);

        if (version is null)
            return new(default, "Version not found.");

        // the old version is saved again as the newest one
        return new(await store.Add(command.ProjectId, version.Snapshot, ct));
    }
}