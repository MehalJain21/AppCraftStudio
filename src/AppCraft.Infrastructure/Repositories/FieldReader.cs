using AppCraft.Application.Tables;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AppCraft.Infrastructure.Data;

public class FieldReader(IConfiguration config) : IFieldReader
{
    public async Task<IEnumerable<FieldItem>> Fields(Guid tableId, Guid userId, CancellationToken ct)
    {
        const string sql = """
            SELECT f.id, f.name, f.type,
                   f.is_required AS isrequired,
                   f.is_unique AS isunique,
                   f.max_length AS maxlength
            FROM app_fields f
            JOIN app_tables t ON t.id = f.table_id
            JOIN projects p ON p.id = t.project_id
            JOIN team_members m ON m.team_id = p.team_id AND m.user_id = @userId
            WHERE f.table_id = @tableId
            ORDER BY f.name
            """;

        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        return await connection.QueryAsync<FieldItem>(
            new CommandDefinition(sql, new { tableId, userId }, cancellationToken: ct));
    }
}