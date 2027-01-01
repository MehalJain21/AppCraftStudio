using AppCraft.Application.Code;
using AppCraft.Infrastructure.Data;
using Xunit;

namespace AppCraft.Tests;

public class UniqueRuleTests
{
    [Fact]
    public void Unique_field_gets_a_unique_index()
    {
        var table = new TableDesign("students",
        [
            new FieldDesign("phone", "Text", true, 10, IsUnique: true),
            new FieldDesign("city", "Text", false, null)
        ]);

        var files = new CodeGenerator().Generate([table]);
        var sql = files.Single(f => f.Path == "Database/Students.sql").Content;

        Assert.Contains("CREATE UNIQUE INDEX IF NOT EXISTS \"UX_Students_Phone\"", sql);
        Assert.DoesNotContain("UX_Students_City", sql);

                var controller = files.Single(f => f.Path == "Controllers/StudentsController.cs").Content;

        Assert.Contains("UniqueViolation", controller);
        Assert.Contains("UX_Students_", controller);

           
    }

        [Fact]
    public void New_fields_are_added_to_old_tables()
    {
        var table = new TableDesign("students", [new FieldDesign("email", "Text", true, 50)]);

        var files = new CodeGenerator().Generate([table]);
        var sql = files.Single(f => f.Path == "Database/Students.sql").Content;

        Assert.Contains("ADD COLUMN IF NOT EXISTS \"Email\" varchar(50);", sql);
    }

        [Fact]
    public void Linked_table_gets_the_parent_id()
    {
        var courses = new TableDesign("courses", [new FieldDesign("title", "Text", true, 50)]);
        var students = new TableDesign("students",
            [new FieldDesign("name", "Text", true, 50)], ["courses"]);

        var files = new CodeGenerator().Generate([students, courses]);
        var sql = files.Single(f => f.Path == "Database/Links/links.sql").Content;

        Assert.Contains("ALTER TABLE \"Students\" ADD COLUMN IF NOT EXISTS \"CoursesId\"", sql);
        Assert.Contains("REFERENCES \"Courses\"", sql);

                var model = files.Single(f => f.Path == "Models/Students.cs").Content;
        var store = files.Single(f => f.Path == "Data/StudentsStore.cs").Content;

        Assert.Contains("public Guid? CoursesId", model);
        Assert.Contains("@CoursesId", store);


                var page = files.Single(f => f.Path == "client/src/pages/StudentsPage.tsx").Content;

        Assert.Contains("<select name=\"coursesId\">", page);
        Assert.Contains("fetch('/api/Courses')", page);
}


      
       
}