using System.Text.Json.Nodes;

namespace AppCraft.Application.Publishing;

public record SavedPage(Guid Id, string Name, JsonNode? Layout);
public record SavedApp(List<SavedPage> Pages, List<OldTable> Design);

public static class VersionDiff
{
    public static List<string> Compare(SavedApp before, SavedApp after)
    {
        var changes = new List<string>();

        foreach (var table in after.Design)
        {
            var old = before.Design.FirstOrDefault(t => t.Name == table.Name);

            if (old is null)
            {
                changes.Add($"Table '{table.Name}' added");
                continue;
            }

            foreach (var field in table.Fields)
            {
                var previous = old.Fields.FirstOrDefault(f => f.Name == field.Name);

                if (previous is null) changes.Add($"{table.Name}: field '{field.Name}' added");
                else if (previous != field) changes.Add($"{table.Name}: field '{field.Name}' changed");
            }

            foreach (var field in old.Fields.Where(f => table.Fields.All(x => x.Name != f.Name)))
                changes.Add($"{table.Name}: field '{field.Name}' removed");
        }

        foreach (var table in before.Design.Where(t => after.Design.All(x => x.Name != t.Name)))
            changes.Add($"Table '{table.Name}' removed");

        foreach (var page in after.Pages)
        {
            var old = before.Pages.FirstOrDefault(p => p.Id == page.Id);

            if (old is null) changes.Add($"Page '{page.Name}' added");
            else if (!JsonNode.DeepEquals(old.Layout, page.Layout)) changes.Add($"Page '{page.Name}' changed");
        }

        foreach (var page in before.Pages.Where(p => after.Pages.All(x => x.Id != p.Id)))
            changes.Add($"Page '{page.Name}' removed");

        return changes;
    }
}