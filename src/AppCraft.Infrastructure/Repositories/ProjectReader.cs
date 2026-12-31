using AppCraft.Application.Projects;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AppCraft.Infrastructure.Data;

public class ProjectReader(IConfiguration config) : IProjectReader
{
    public async Task<IEnumerable<ProjectItem>> List(Guid userId, bool templates, CancellationToken ct)
    {
        const string sql = """
            SELECT p.id, p.name, p.description,
                   p.is_template AS IsTemplate, p.updated_at AS UpdatedAt
            FROM projects p
            JOIN team_members m ON m.team_id = p.team_id
            WHERE m.user_id = @userId AND p.is_template = @templates
            ORDER BY p.updated_at DESC
            """;

        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        return await connection.QueryAsync<ProjectItem>(
            new CommandDefinition(sql, new { userId, templates }, cancellationToken: ct));
    }
}