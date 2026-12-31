namespace AppCraft.Infrastructure.Data;

internal static class DataTemplates
{
           public const string Table = """
        CREATE TABLE IF NOT EXISTS "{{ name }}" (
            "Id" uuid PRIMARY KEY
        {{~ for f in fields ~}}
            , "{{ f.name }}" {{ f.sql }}
        {{~ end ~}}
        );
        {{~ for f in fields ~}}
        ALTER TABLE "{{ name }}" ADD COLUMN IF NOT EXISTS "{{ f.name }}" {{ f.column_type }};
        {{~ end ~}}
        {{~ for f in fields ~}}
        {{~ if f.unique ~}}
        CREATE UNIQUE INDEX IF NOT EXISTS "UX_{{ name }}_{{ f.name }}" ON "{{ name }}" ("{{ f.name }}");
        {{~ end ~}}
        {{~ end ~}}
        """;

    public const string Store = """"
        using Dapper;
        using Generated.Interfaces;
        using Generated.Models;
        using Microsoft.Extensions.Configuration;
        using Npgsql;

        namespace Generated.Data;

        public class {{ name }}Store(IConfiguration config) : I{{ name }}Store
        {
            private NpgsqlConnection Open() => new(config.GetConnectionString("Default"));

            public async Task Add({{ name }} item, CancellationToken ct)
            {
                const string sql = """
                  INSERT INTO "{{ name }}" ("Id"{{ for f in fields }}, "{{ f.name }}"{{ end }}{{ for p in parents }}, "{{ p }}"{{ end }})
                    VALUES (@Id{{ for f in fields }}, @{{ f.name }}{{ end }}{{ for p in parents }}, @{{ p }}{{ end }})
                    """;

                await using var connection = Open();
                await connection.ExecuteAsync(new CommandDefinition(sql, item, cancellationToken: ct));
            }

            public async Task<bool> Delete(Guid id, CancellationToken ct)
            {
                const string sql = """DELETE FROM "{{ name }}" WHERE "Id" = @id""";

                await using var connection = Open();
                return await connection.ExecuteAsync(
                    new CommandDefinition(sql, new { id }, cancellationToken: ct)) > 0;
            }

            public async Task<IEnumerable<{{ name }}>> List(CancellationToken ct)
            {
                const string sql = """SELECT * FROM "{{ name }}" """;

                await using var connection = Open();
                return await connection.QueryAsync<{{ name }}>(
                    new CommandDefinition(sql, cancellationToken: ct));
            }
        }
        """";

       public const string Controller = """
        using Generated.Commands;
        using Generated.Interfaces;
        using Generated.Models;
        using Generated.Queries;
        using Microsoft.AspNetCore.Mvc;
        using Npgsql;

        namespace Generated.Controllers;

        [ApiController]
        [Route("api/{{ name }}")]
        public class {{ name }}Controller : ControllerBase
        {
            [HttpGet]
            public async Task<IActionResult> List(
                [FromServices] IQueryHandler<List{{ name }}Query, IEnumerable<{{ name }}>> handler,
                CancellationToken ct) =>
                Ok(await handler.Handle(new(), ct));

            [HttpPost]
            public async Task<IActionResult> Create(Create{{ name }}Command command,
                [FromServices] ICommandHandler<Create{{ name }}Command, Guid> handler,
                CancellationToken ct)
            {
                try
                {
                    return Ok(new { id = await handler.Handle(command, ct) });
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
                {
                    var field = ex.ConstraintName?.Replace("UX_{{ name }}_", "");
                    return Conflict(new { error = $"This {field} already exists." });
                }
            }

            [HttpDelete("{id:guid}")]
            public async Task<IActionResult> Delete(Guid id,
                [FromServices] ICommandHandler<Delete{{ name }}Command, bool> handler,
                CancellationToken ct) =>
                await handler.Handle(new(id), ct) ? NoContent() : NotFound();
        }
        """;
}