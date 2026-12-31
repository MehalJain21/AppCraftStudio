using AppCraft.Application.Code;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AppCraft.Infrastructure.Data;

public class DesignReader(IConfiguration config) : IDesignReader
{
    private record Row(
        string TableName, string? FieldName, string? Type, bool? IsRequired, int? MaxLength,
        bool? IsUnique);

    private record Link(string Parent, string Child);

    public async Task<List<TableDesign>> Read(Guid projectId, Guid userId, CancellationToken ct)
    {
        const string sql = """
            SELECT t.name AS tablename, f.name AS fieldname, f.type,
                   f.is_required AS isrequired, f.max_length AS maxlength,
                   f.is_unique AS isunique
            FROM app_tables t
            JOIN projects p ON p.id = t.project_id
            JOIN team_members m ON m.team_id = p.team_id AND m.user_id = @userId
            LEFT JOIN app_fields f ON f.table_id = t.id
            WHERE t.project_id = @projectId
            ORDER BY t.name, f.name
            """;

        const string linkSql = """
            SELECT p.name AS parent, c.name AS child
            FROM app_links l
            JOIN app_tables p ON p.id = l.from_table_id
            JOIN app_tables c ON c.id = l.to_table_id
            WHERE c.project_id = @projectId AND l.type = 'OneToMany'
            """;

        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        var rows = await connection.QueryAsync<Row>(
            new CommandDefinition(sql, new { projectId, userId }, cancellationToken: ct));

        var links = (await connection.QueryAsync<Link>(
            new CommandDefinition(linkSql, new { projectId }, cancellationToken: ct))).ToList();

        return rows
            .GroupBy(r => r.TableName)
            .Select(g => new TableDesign(g.Key, g
                .Where(r => r.FieldName is not null)
                .Select(r => new FieldDesign(
                    r.FieldName!, r.Type!, r.IsRequired ?? false, r.MaxLength,
                    r.IsUnique ?? false))
                .ToList(),
                links.Where(l => l.Child == g.Key).Select(l => l.Parent).ToList()))
            .ToList();
    }
}