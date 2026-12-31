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

        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        var rows = await connection.QueryAsync<Row>(
            new CommandDefinition(sql, new { projectId, userId }, cancellationToken: ct));

        return rows
            .GroupBy(r => r.TableName)
            .Select(g => new TableDesign(g.Key, g
                .Where(r => r.FieldName is not null)
                .Select(r => new FieldDesign(
                    r.FieldName!, r.Type!, r.IsRequired ?? false, r.MaxLength,
                    r.IsUnique ?? false))
                .ToList()))
            .ToList();
    }
}