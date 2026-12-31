using AppCraft.Application.Pages;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AppCraft.Infrastructure.Data;

public class PageReader(IConfiguration config) : IPageReader
{
    public async Task<IEnumerable<PageItem>> Pages(Guid projectId, Guid userId, CancellationToken ct)
    {
        const string sql = """
            SELECT a.id, a.name
            FROM app_pages a
            JOIN projects p ON p.id = a.project_id
            JOIN team_members m ON m.team_id = p.team_id AND m.user_id = @userId
            WHERE a.project_id = @projectId
            ORDER BY a.created_at
            """;

        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        return await connection.QueryAsync<PageItem>(
            new CommandDefinition(sql, new { projectId, userId }, cancellationToken: ct));
    }

    public async Task<PageDetail?> Page(Guid projectId, Guid pageId, Guid userId, CancellationToken ct)
    {
        const string sql = """
            SELECT a.id, a.name, a.layout::text AS layout
            FROM app_pages a
            JOIN projects p ON p.id = a.project_id
            JOIN team_members m ON m.team_id = p.team_id AND m.user_id = @userId
            WHERE a.project_id = @projectId AND a.id = @pageId
            """;

        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        return await connection.QueryFirstOrDefaultAsync<PageDetail>(
            new CommandDefinition(sql, new { projectId, pageId, userId }, cancellationToken: ct));
    }
}