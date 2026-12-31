using System.Text.Json.Nodes;
using AppCraft.Application.Publishing;
using Xunit;

namespace AppCraft.Tests;

public class PublishingTests
{
    // helper: an app with one Students table
    private static SavedApp App(params OldField[] fields) =>
        new([], [new OldTable("Students", fields.ToList())]);

    private static readonly OldField Name = new("Name", "Text", true, 100);
    private static readonly OldField Age = new("Age", "Number", false, null);

    [Fact]
    public void Same_design_has_no_changes()
    {
        var changes = VersionDiff.Compare(App(Name), App(Name));

        Assert.Empty(changes);
    }

    [Fact]
    public void New_field_is_reported()
    {
        var changes = VersionDiff.Compare(App(Name), App(Name, Age));

        Assert.Equal("Students: field 'Age' added", Assert.Single(changes));
    }

    [Fact]
    public void Removed_field_is_reported()
    {
        var changes = VersionDiff.Compare(App(Name, Age), App(Name));

        Assert.Equal("Students: field 'Age' removed", Assert.Single(changes));
    }

    [Fact]
    public void Changed_field_is_reported()
    {
        var changedName = Name with { MaxLength = 50 };

        var changes = VersionDiff.Compare(App(Name), App(changedName));

        Assert.Equal("Students: field 'Name' changed", Assert.Single(changes));
    }

    [Fact]
    public void Changed_page_is_reported()
    {
        var id = Guid.NewGuid();
        var before = new SavedApp([new(id, "Home", JsonNode.Parse("[]"))], []);
        var after = new SavedApp([new(id, "Home", JsonNode.Parse("[1]"))], []);

        var changes = VersionDiff.Compare(before, after);

        Assert.Equal("Page 'Home' changed", Assert.Single(changes));
    }

    [Fact]
    public void Rehearsal_fails_when_table_is_deleted()
    {
        var issues = ActionReplay.Run(["Name"], null, null, true);

        Assert.Equal("The table was deleted or renamed.", Assert.Single(issues).Message);
    }
}