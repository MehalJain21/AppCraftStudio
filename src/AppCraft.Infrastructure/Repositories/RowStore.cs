using AppCraft.Application.Publishing;
using AppCraft.Domain;
using Microsoft.EntityFrameworkCore;

namespace AppCraft.Infrastructure.Data;

public class RowStore(AppDbContext db) : IRowStore
{
    public Task<int> Count(Guid projectId, CancellationToken ct) =>
        db.AppRows.CountAsync(r => r.ProjectId == projectId, ct);

    public async Task Add(AppRow row, CancellationToken ct)
    {
        db.AppRows.Add(row);
        await db.SaveChangesAsync(ct);
    }

    // newest 100 rows, shown oldest first
    public async Task<List<AppRow>> List(Guid projectId, string tableName, CancellationToken ct)
    {
        var latest = await db.AppRows.AsNoTracking()
            .Where(r => r.ProjectId == projectId && r.TableName == tableName)
            .OrderByDescending(r => r.CreatedAt)
            .Take(100)
            .ToListAsync(ct);

        latest.Reverse();
        return latest;
    }
}