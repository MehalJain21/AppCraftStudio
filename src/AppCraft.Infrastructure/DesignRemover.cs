using AppCraft.Application.Tables;
using Microsoft.EntityFrameworkCore;

namespace AppCraft.Infrastructure.Data;

public class DesignRemover(AppDbContext db) : IDesignRemover
{
    public async Task<bool> Remove(string kind, Guid id, Guid userId, CancellationToken ct)
    {
        // tables this user is allowed to change
        var mine = db.AppTables.Where(t => db.Projects.Any(
            p => p.Id == t.ProjectId && db.TeamMembers.Any(
                m => m.TeamId == p.TeamId && m.UserId == userId && m.Role != "Viewer")));

        var deleted = kind switch
        {
            "table" => await mine.Where(t => t.Id == id).ExecuteDeleteAsync(ct),
            "field" => await db.AppFields
                .Where(f => f.Id == id && mine.Any(t => t.Id == f.TableId))
                .ExecuteDeleteAsync(ct),
            "link" => await db.AppLinks
                .Where(l => l.Id == id && mine.Any(t => t.Id == l.FromTableId))
                .ExecuteDeleteAsync(ct),
            _ => 0
        };

        return deleted > 0;
    }
}