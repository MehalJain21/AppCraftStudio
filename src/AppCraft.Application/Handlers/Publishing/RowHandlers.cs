using System.Globalization;
using System.Text.Json;
using AppCraft.Domain;

namespace AppCraft.Application.Publishing;

public class SaveRowHandler(IVersionReader versions, IRowStore rows)
    : ICommandHandler<SaveRowCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(SaveRowCommand command, CancellationToken ct)
    {
        var (projectId, tableName, values) = command;

        var version = await versions.Latest(projectId, ct);
        if (version is null) return new(default, "This app is not published.");

        var design = JsonSerializer.Deserialize<OldDesign>(version.Snapshot, JsonSerializerOptions.Web);
        var table = design?.Design.FirstOrDefault(t =>
            t.Name.Equals(tableName, StringComparison.OrdinalIgnoreCase));

        if (table is null || values is null) return new(default, "Invalid data.");

        // anyone can call this, so keep only real fields and check each value
        var clean = new Dictionary<string, string>();

        foreach (var field in table.Fields)
        {
            var value = values.GetValueOrDefault(field.Name) ?? "";

            if (value == "")
            {
                if (field.IsRequired && field.Type != "YesNo")
                    return new(default, $"{field.Name} is required.");
            }
            else if (value.Length > (field.MaxLength ?? 1000) || !Accepts(field.Type, value))
            {
                return new(default, $"{field.Name} is not valid.");
            }

            clean[field.Name] = value;
        }

        if (await rows.Count(projectId, ct) >= 500)
            return new(default, "This app's storage is full.");

        await rows.Add(new AppRow
        {
            ProjectId = projectId,
            TableName = table.Name,
            Data = JsonSerializer.Serialize(clean)
        }, ct);

        return new(true);
    }

    private static bool Accepts(string type, string value) => type switch
    {
        "Number" => int.TryParse(value, out _),
        "Decimal" => decimal.TryParse(value, CultureInfo.InvariantCulture, out _),
        "YesNo" => value is "Yes" or "No",
        "Date" => DateOnly.TryParse(value, CultureInfo.InvariantCulture, out _),
        _ => true
    };
}

public class ListRowsHandler(IRowStore rows)
    : IQueryHandler<ListRowsQuery, List<Dictionary<string, string>>>
{
    public async Task<List<Dictionary<string, string>>> Handle(ListRowsQuery query, CancellationToken ct)
    {
        var saved = await rows.List(query.ProjectId, query.TableName, ct);

        return saved
            .Select(r => JsonSerializer.Deserialize<Dictionary<string, string>>(r.Data) ?? [])
            .ToList();
    }
}