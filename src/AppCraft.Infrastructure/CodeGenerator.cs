using AppCraft.Application.Code;
using Scriban;

namespace AppCraft.Infrastructure.Data;

public class CodeGenerator : ICodeGenerator
{
    // shared by all tables, made only once
    private const string SharedCode = """
        namespace Generated.Interfaces;

        public interface ICommandHandler<TCommand, TResult>
        {
            Task<TResult> Handle(TCommand command, CancellationToken ct);
        }

        public interface IQueryHandler<TQuery, TResult>
        {
            Task<TResult> Handle(TQuery query, CancellationToken ct);
        }
        """;

   private const string ModelTemplate = """
        using System.ComponentModel.DataAnnotations;

        namespace Generated.Models;

        public class {{ name }}
        {
            public Guid Id { get; set; }
        {{~ for f in fields ~}}
        {{~ if f.max ~}}
            [MaxLength({{ f.max }})]
        {{~ end ~}}
            public {{ f.type }} {{ f.name }} { get; set; }{{ f.init }}
        {{~ end ~}}
        {{~ for p in parents ~}}
            public Guid? {{ p }} { get; set; }
        {{~ end ~}}
        }
        """;

    private const string CommandTemplate = """
        namespace Generated.Commands;

        public record Create{{ name }}Command(
            {{~ for f in fields ~}}
            {{ f.type }} {{ f.name }}{{ if !for.last || parents.size > 0 }},{{ end }}
            {{~ end ~}}
            {{~ for p in parents ~}}
            Guid? {{ p }} = null{{ if !for.last }},{{ end }}
            {{~ end ~}}
        );

        public record Delete{{ name }}Command(Guid Id);
        """;

    private const string QueryTemplate = """
        namespace Generated.Queries;

        public record List{{ name }}Query();
        """;

    private const string StoreTemplate = """
        using Generated.Models;

        namespace Generated.Interfaces;

        public interface I{{ name }}Store
        {
            Task Add({{ name }} item, CancellationToken ct);
            Task<bool> Delete(Guid id, CancellationToken ct);
            Task<IEnumerable<{{ name }}>> List(CancellationToken ct);
        }
        """;

     private const string HandlerTemplate = """
        using Generated.Commands;
        using Generated.Interfaces;
        using Generated.Models;
        using Generated.Queries;

        namespace Generated.Handlers;

        public class Create{{ name }}Handler(I{{ name }}Store store)
            : ICommandHandler<Create{{ name }}Command, Guid>
        {
            public async Task<Guid> Handle(Create{{ name }}Command command, CancellationToken ct)
            {
                var item = new {{ name }}
                {
                    Id = Guid.NewGuid(),
        {{~ for f in fields ~}}
                    {{ f.name }} = command.{{ f.name }},
        {{~ end ~}}
        {{~ for p in parents ~}}
                    {{ p }} = command.{{ p }},
        {{~ end ~}}
                };

                await store.Add(item, ct);
                return item.Id;
            }
        }

        public class Delete{{ name }}Handler(I{{ name }}Store store)
            : ICommandHandler<Delete{{ name }}Command, bool>
        {
            public Task<bool> Handle(Delete{{ name }}Command command, CancellationToken ct) =>
                store.Delete(command.Id, ct);
        }

        public class List{{ name }}Handler(I{{ name }}Store store)
            : IQueryHandler<List{{ name }}Query, IEnumerable<{{ name }}>>
        {
            public Task<IEnumerable<{{ name }}>> Handle(List{{ name }}Query query, CancellationToken ct) =>
                store.List(ct);
        }
        """;

    public List<CodeFile> Generate(List<TableDesign> tables)
    {
        if (tables.Count == 0) return [];

        var names = new { Tables = tables.Select(t => Capital(t.Name)).ToList() };

        // files made only once for the whole app
        var files = new List<CodeFile>
        {
            new("Interfaces/Handlers.cs", SharedCode),
            new("GeneratedApp.csproj", ProjectTemplates.Csproj),
            new("appsettings.json", ProjectTemplates.Settings),
            new("Program.cs", Template.Parse(ProjectTemplates.Startup).Render(names)),
            new("Tests/GeneratedApp.Tests.csproj", TestTemplates.Csproj)
        };

        files.AddRange(ReactTemplates.Files(tables));

                var links = tables.SelectMany(t => (t.Parents ?? []).Select(p =>
            $"ALTER TABLE \"{Capital(t.Name)}\" ADD COLUMN IF NOT EXISTS \"{Capital(p)}Id\" " +
            $"uuid REFERENCES \"{Capital(p)}\" (\"Id\") ON DELETE SET NULL;")).ToList();

        if (links.Count > 0)
            files.Add(new("Database/Links/links.sql", string.Join("\n", links)));

        // files made for every table
        foreach (var table in tables)
        {
            var name = Capital(table.Name);
            var model = new
            {
                Name = name,
                 Parents = (table.Parents ?? []).Select(p => $"{Capital(p)}Id").ToList(),
                Fields = table.Fields.Select(f => new
                {
                    Name = Capital(f.Name),
                    Type = CsType(f.Type) + (f.IsRequired ? "" : "?"),
                    Max = f.MaxLength,
                    Init = f.Type == "Text" && f.IsRequired ? " = \"\";" : "",
                    Sql = SqlType(f) + (f.IsRequired ? " NOT NULL" : ""),
                    Sample = SampleValue(f.Type),
                    Unique = f.IsUnique,
                     ColumnType = SqlType(f)

                }).ToList()
            };

            void Add(string path, string template) =>
                files.Add(new(path, Template.Parse(template).Render(model)));

            Add($"Models/{name}.cs", ModelTemplate);
            Add($"Commands/{name}Commands.cs", CommandTemplate);
            Add($"Queries/{name}Queries.cs", QueryTemplate);
            Add($"Interfaces/I{name}Store.cs", StoreTemplate);
            Add($"Handlers/{name}Handlers.cs", HandlerTemplate);        
            Add($"Database/{name}.sql", DataTemplates.Table);
            Add($"Data/{name}Store.cs", DataTemplates.Store);
            Add($"Controllers/{name}Controller.cs", DataTemplates.Controller);
            Add($"Tests/{name}Tests.cs", TestTemplates.Tests);
        }

        return files;
    }

    private static string CsType(string type) => type switch
    {
        "Number" => "int",
        "Decimal" => "decimal",
        "YesNo" => "bool",
        "Date" => "DateTime",
        _ => "string"
    };

    private static string SqlType(FieldDesign field) => field.Type switch
    {
        "Number" => "integer",
        "Decimal" => "numeric",
        "YesNo" => "boolean",
        "Date" => "timestamp",
        _ => field.MaxLength is null ? "text" : $"varchar({field.MaxLength})"
    };

    private static string SampleValue(string type) => type switch
    {
        "Number" => "1",
        "Decimal" => "1.5m",
        "YesNo" => "true",
        "Date" => "new DateTime(2026, 1, 1)",
        _ => "\"Test\""
    };

    private static string Capital(string text) => char.ToUpper(text[0]) + text[1..];
}