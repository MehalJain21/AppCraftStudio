using AppCraft.Application.Publishing;
using AppCraft.Domain;
using Microsoft.EntityFrameworkCore;

namespace AppCraft.Infrastructure.Data;

public class ActionStore(AppDbContext db) : IActionStore
{
    public Task<int> Count(Guid projectId, CancellationToken ct) =>
        db.AppActions.CountAsync(a => a.ProjectId == projectId, ct);

    public async Task Add(AppAction action, CancellationToken ct)
    {
        db.AppActions.Add(action);
        await db.SaveChangesAsync(ct);
    }

    public Task<List<AppAction>> List(Guid projectId, CancellationToken ct) =>
        db.AppActions.AsNoTracking().Where(a => a.ProjectId == projectId).ToListAsync(ct);
}