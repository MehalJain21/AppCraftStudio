using AppCraft.Application.Tables;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AppCraft.Infrastructure.Data;

public class TableReader(IConfiguration config) : ITableReader
{
    public async Task<IEnumerable<TableItem>> Tables(Guid projectId, Guid userId, CancellationToken ct)
    {
        const string sql = """
            SELECT t.id, t.name,
                   (SELECT COUNT(*) FROM app_fields f WHERE f.table_id = t.id)::int AS fieldcount
            FROM app_tables t
            JOIN projects p ON p.id = t.project_id
            JOIN team_members m ON m.team_id = p.team_id AND m.user_id = @userId
            WHERE t.project_id = @projectId
            ORDER BY t.created_at
            """;

        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        return await connection.QueryAsync<TableItem>(
            new CommandDefinition(sql, new { projectId, userId }, cancellationToken: ct));
    }
}