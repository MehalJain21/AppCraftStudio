using AppCraft.Application.Tables;
using AppCraft.Domain;
using Microsoft.EntityFrameworkCore;

namespace AppCraft.Infrastructure.Data;

public class FieldWriter(AppDbContext db) : IFieldWriter
{
    public Task<bool> CanEdit(Guid tableId, Guid userId, CancellationToken ct) =>
        db.AppTables.AnyAsync(t => t.Id == tableId && db.Projects.Any(
            p => p.Id == t.ProjectId && db.TeamMembers.Any(
                m => m.TeamId == p.TeamId && m.UserId == userId && m.Role != "Viewer")), ct);

    public Task<bool> NameExists(Guid tableId, string name, CancellationToken ct) =>
        db.AppFields.AnyAsync(
            f => f.TableId == tableId && f.Name.ToLower() == name.ToLower(), ct);

    public async Task Add(AppField field, CancellationToken ct)
    {
        db.AppFields.Add(field);
        await db.SaveChangesAsync(ct);
    }
}