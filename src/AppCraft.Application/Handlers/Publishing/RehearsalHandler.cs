using System.Text.Json;
using AppCraft.Application.Code;
using AppCraft.Application.Pages;
using AppCraft.Application.Tables;

namespace AppCraft.Application.Publishing;

public class RehearsalHandler(
    IPageWriter access,
    IPageReader pages,
    ITableReader tables,
    IDesignReader design,
    IActionStore actions,
    IVersionReader versions)
    : IQueryHandler<RehearsalQuery, Result<RehearsalReport>>
{
    private record WidgetInfo(string Type, string TableId);

    public async Task<Result<RehearsalReport>> Handle(RehearsalQuery query, CancellationToken ct)
    {
        var (userId, projectId) = query;

        if (!await access.CanEdit(projectId, userId, ct))
            return new(default, "You cannot check this project.");

        var newDesign = await design.Read(projectId, userId, ct);
        var tableList = await tables.Tables(projectId, userId, ct);

        // which tables have a form on some page?
        var formTables = new HashSet<Guid>();

        foreach (var item in await pages.Pages(projectId, userId, ct))
        {
            var page = await pages.Page(projectId, item.Id, userId, ct);
            if (page is null) continue;

            var widgets = JsonSerializer.Deserialize<List<WidgetInfo>>(page.Layout, JsonSerializerOptions.Web) ?? [];

            foreach (var widget in widgets)
                if (widget.Type == "form" && Guid.TryParse(widget.TableId, out var id))
                    formTables.Add(id);
        }

        var recorded = await actions.List(projectId, ct);
        var oldDesigns = new Dictionary<int, List<OldTable>>();
        var found = new List<(string Table, Issue Issue)>();
        var failed = 0;

        foreach (var action in recorded)
        {
            if (!oldDesigns.TryGetValue(action.VersionNumber, out var oldTables))
            {
                var version = await versions.Version(projectId, action.VersionNumber, ct);

                oldTables = version is null
                    ? []
                    : JsonSerializer.Deserialize<OldDesign>(version.Snapshot, JsonSerializerOptions.Web)?.Design ?? [];

                oldDesigns[action.VersionNumber] = oldTables;
            }

            var name = action.TableName;
            var oldTable = oldTables.FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            var table = newDesign.FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            var hasForm = tableList.Any(t =>
                t.Name.Equals(name, StringComparison.OrdinalIgnoreCase) && formTables.Contains(t.Id));

            var filled = JsonSerializer.Deserialize<List<string>>(action.Fields) ?? [];
            var issues = ActionReplay.Run(filled, oldTable, table, hasForm);

            if (issues.Count > 0) failed++;
            found.AddRange(issues.Select(issue => (name, issue)));
        }

        // join the same problem into one line with a count
        var problems = found
            .GroupBy(x => x)
            .Select(g => new Problem(g.Key.Table, g.Key.Issue.Message, g.Key.Issue.Fix, g.Count()))
            .ToList();

        return new(new RehearsalReport(recorded.Count, failed, problems));
    }
}