using System.Globalization;
using AppCraft.Application.Code;

namespace AppCraft.Application.Publishing;

public record OldField(string Name, string Type, bool IsRequired, int? MaxLength);
public record OldTable(string Name, List<OldField> Fields);
public record OldDesign(List<OldTable> Design);
public record Issue(string Message, string Fix);

public static class ActionReplay
{
    public static List<Issue> Run(List<string> filled, OldTable? oldTable, TableDesign? table, bool hasForm)
    {
        if (table is null)
            return [new("The table was deleted or renamed.", "Add the table back with the same name.")];

        var issues = new List<Issue>();

        if (!hasForm)
            issues.Add(new("No page has a form for this table.", "Add a Form widget in the page builder."));

        foreach (var name in filled)
        {
            var field = table.Fields.FirstOrDefault(f => Same(f.Name, name));

            if (field is null)
            {
                issues.Add(new($"Field '{name}' no longer exists, so its value is lost.",
                    $"Add the field '{name}' back."));
                continue;
            }

            var old = oldTable?.Fields.FirstOrDefault(f => Same(f.Name, name));
            if (old is null) continue;

            var fake = FakeValue(old);

            if (!Accepts(field.Type, fake))
                issues.Add(new($"Field '{name}' changed from {old.Type} to {field.Type}. Old values are rejected.",
                    $"Change '{name}' back to {old.Type}."));
            else if (field.Type == "Text" && field.MaxLength < fake.Length)
                issues.Add(new($"Field '{name}' now allows only {field.MaxLength} characters.",
                    $"Raise the max length to at least {fake.Length}."));
        }

        foreach (var field in table.Fields)
        {
            if (field.IsRequired && field.Type != "YesNo" && !filled.Any(n => Same(n, field.Name)))
                issues.Add(new($"Field '{field.Name}' is required, but users did not fill it.",
                    $"Make '{field.Name}' optional."));
        }

        return issues;
    }

    private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    // fake value that the OLD version would have accepted
    private static string FakeValue(OldField field) => field.Type switch
    {
        "Number" => "25",
        "Decimal" => "10.5",
        "YesNo" => "Yes",
        "Date" => "2026-01-01",
        _ => new string('a', field.MaxLength ?? 100)
    };

    private static bool Accepts(string type, string value) => type switch
    {
        "Number" => int.TryParse(value, out _),
        "Decimal" => decimal.TryParse(value, CultureInfo.InvariantCulture, out _),
        "YesNo" => value is "Yes" or "No",
        "Date" => DateOnly.TryParse(value, CultureInfo.InvariantCulture, out _),
        _ => true
    };
}