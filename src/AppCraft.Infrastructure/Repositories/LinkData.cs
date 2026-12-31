using AppCraft.Application.Tables;
using AppCraft.Domain;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AppCraft.Infrastructure.Data;

public class LinkReader(IConfiguration config) : ILinkReader
{
    public async Task<IEnumerable<LinkItem>> Links(Guid projectId, Guid userId, CancellationToken ct)
    {
        const string sql = """
            SELECT l.id, a.name AS fromtable, b.name AS totable, l.type
            FROM app_links l
            JOIN app_tables a ON a.id = l.from_table_id
            JOIN app_tables b ON b.id = l.to_table_id
            JOIN projects p ON p.id = a.project_id
            JOIN team_members m ON m.team_id = p.team_id AND m.user_id = @userId
            WHERE a.project_id = @projectId
            ORDER BY a.name, b.name
            """;

        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        return await connection.QueryAsync<LinkItem>(
            new CommandDefinition(sql, new { projectId, userId }, cancellationToken: ct));
    }
}

public class LinkWriter(AppDbContext db) : ILinkWriter
{
    public async Task<bool> TablesInProject(
        Guid projectId, Guid fromId, Guid toId, CancellationToken ct) =>
        await db.AppTables.CountAsync(
            t => t.ProjectId == projectId && (t.Id == fromId || t.Id == toId), ct) == 2;

    public Task<bool> Exists(Guid fromId, Guid toId, CancellationToken ct) =>
        db.AppLinks.AnyAsync(l =>
            (l.FromTableId == fromId && l.ToTableId == toId) ||
            (l.FromTableId == toId && l.ToTableId == fromId), ct);

    public async Task Add(AppLink link, CancellationToken ct)
    {
        db.AppLinks.Add(link);
        await db.SaveChangesAsync(ct);
    }
}