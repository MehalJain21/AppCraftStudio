using AppCraft.Application;
using AppCraft.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AppCraft.Infrastructure.Data;

public class UserWriter(AppDbContext db) : IUserWriter
{
    public async Task<bool> Add(User user, Team team, TeamMember member, CancellationToken ct)
    {
        db.AddRange(user, team, member);

        try
        {
            await db.SaveChangesAsync(ct); // saves all three, or none
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation
        })
        {
            return false;
        }
    }
}