using AppCraft.Application.Teams;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AppCraft.Infrastructure.Data;

public class TeamReader(IConfiguration config) : ITeamReader
{
    public async Task<IEnumerable<TeamItem>> Teams(Guid userId, CancellationToken ct)
    {
        const string sql = """
            SELECT t.id, t.name, m.role
            FROM teams t
            JOIN team_members m ON m.team_id = t.id
            WHERE m.user_id = @userId
            ORDER BY t.created_at
            """;

        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        return await connection.QueryAsync<TeamItem>(
            new CommandDefinition(sql, new { userId }, cancellationToken: ct));
    }

    public async Task<IEnumerable<MemberItem>> Members(Guid teamId, Guid userId, CancellationToken ct)
    {
        const string sql = """
            SELECT u.name, u.email, m.role
            FROM team_members m
            JOIN users u ON u.id = m.user_id
            WHERE m.team_id = @teamId
              AND EXISTS (SELECT 1 FROM team_members
                          WHERE team_id = @teamId AND user_id = @userId)
            ORDER BY u.name
            """;

        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        return await connection.QueryAsync<MemberItem>(
            new CommandDefinition(sql, new { teamId, userId }, cancellationToken: ct));
    }
}