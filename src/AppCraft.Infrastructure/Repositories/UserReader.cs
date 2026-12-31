using AppCraft.Application;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace AppCraft.Infrastructure.Data;

public class UserReader(IConfiguration config) : IUserReader
{
    public async Task<UserLogin?> FindByEmail(string email, CancellationToken ct)
    {
        const string sql = """
            SELECT id, name, email, password_hash AS PasswordHash
            FROM users
            WHERE email = @email
            """;

        await using var connection = new NpgsqlConnection(config.GetConnectionString("Default"));

        return await connection.QuerySingleOrDefaultAsync<UserLogin>(
            new CommandDefinition(sql, new { email }, cancellationToken: ct));
    }
}