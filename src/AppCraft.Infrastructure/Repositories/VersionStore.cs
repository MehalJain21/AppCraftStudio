using AppCraft.Application.Publishing;
using AppCraft.Domain;
using Microsoft.EntityFrameworkCore;

namespace AppCraft.Infrastructure.Data;

public class VersionStore(AppDbContext db) : IVersionStore
{
    public async Task<int> Add(Guid projectId, string snapshot, CancellationToken ct)
    {
        var last = await db.AppVersions
            .Where(v => v.ProjectId == projectId)
            .MaxAsync(v => (int?)v.Number, ct) ?? 0;

        var version = new AppVersion { ProjectId = projectId, Number = last + 1, Snapshot = snapshot };
        db.AppVersions.Add(version);
        await db.SaveChangesAsync(ct);

        return version.Number;
    }
}