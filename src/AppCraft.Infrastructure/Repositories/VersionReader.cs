using AppCraft.Application.Publishing;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AppCraft.Infrastructure.Data;

public class VersionReader(IConfiguration config) : IVersionReader
{
    public Task<PublishedVersion?> Latest(Guid projectId, CancellationToken ct) =>
        Read("""
            SELECT number, snapshot::text AS snapshot FROM app_versions
            WHERE project_id = @projectId
            ORDER BY number DESC LIMIT 1
            """, new { projectId }, ct);

    public Task<PublishedVersion?> Version(Guid projectId, int number, CancellationToken ct) =>
        Read("""
            SELECT number, snapshot::text AS snapshot FROM app_versions
            WHERE project_id = @projectId AND number = @number
            """, new { projectId, number }, ct);

    public async Task<List<VersionRow>> All(Guid projectId, CancellationToken ct)
    {
        const string sql = """
            SELECT number, created_at AS createdat, snapshot::text AS snapshot
            FROM app_versions
            WHERE project_id = @projectId
            ORDER BY number DESC
            """;

        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        var rows = await connection.QueryAsync<VersionRow>(
            new CommandDefinition(sql, new { projectId }, cancellationToken: ct));

        return rows.ToList();
    }

    private async Task<PublishedVersion?> Read(string sql, object values, CancellationToken ct)
    {
        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        return await connection.QueryFirstOrDefaultAsync<PublishedVersion>(
            new CommandDefinition(sql, values, cancellationToken: ct));
    }
}