using AppCraft.Application.Publishing;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AppCraft.Infrastructure.Data;

public class DashboardReader(IConfiguration config) : IDashboardReader
{
    public async Task<Dashboard> Read(Guid projectId, CancellationToken ct)
    {
        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        async Task<List<T>> Query<T>(string sql) =>
            (await connection.QueryAsync<T>(
                new CommandDefinition(sql, new { projectId }, cancellationToken: ct))).ToList();

        var days = await Query<DayCount>("""
            SELECT to_char(created_at AT TIME ZONE 'Asia/Kolkata', 'YYYY-MM-DD') AS day,
                   count(*) AS actions
            FROM app_actions
            WHERE project_id = @projectId AND created_at > now() - interval '7 days'
            GROUP BY 1 ORDER BY 1
            """);

        var tables = await Query<TableCount>("""
            SELECT table_name AS tablename, count(*) AS actions
            FROM app_actions
            WHERE project_id = @projectId
            GROUP BY table_name ORDER BY count(*) DESC
            """);

        var recent = await Query<Activity>("""
            SELECT text, createdat FROM (
                SELECT 'Someone used the ' || table_name || ' form' AS text, created_at AS createdat
                FROM app_actions WHERE project_id = @projectId
                UNION ALL
                SELECT 'Published version ' || number, created_at
                FROM app_versions WHERE project_id = @projectId
            ) AS history
            ORDER BY createdat DESC LIMIT 15
            """);

       var errors = await Query<Failure>("""
    SELECT message, created_at AS createdat
    FROM publish_failures
    WHERE project_id = @projectId
    ORDER BY created_at DESC LIMIT 5
    """);

return new Dashboard(days, tables, recent, errors);
    }
}