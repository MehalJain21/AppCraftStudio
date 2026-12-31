using AppCraft.Application.Tables;
using AppCraft.Domain;
using Microsoft.EntityFrameworkCore;

namespace AppCraft.Infrastructure.Data;

public class TableWriter(AppDbContext db) : ITableWriter
{
    public Task<bool> CanEdit(Guid projectId, Guid userId, CancellationToken ct) =>
        db.Projects.AnyAsync(p => p.Id == projectId && db.TeamMembers.Any(
            m => m.TeamId == p.TeamId && m.UserId == userId && m.Role != "Viewer"), ct);

    public Task<bool> NameExists(Guid projectId, string name, CancellationToken ct) =>
        db.AppTables.AnyAsync(
            t => t.ProjectId == projectId && t.Name.ToLower() == name.ToLower(), ct);

    public async Task Add(AppTable table, CancellationToken ct)
    {
        db.AppTables.Add(table);
        await db.SaveChangesAsync(ct);
    }
}