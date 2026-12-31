using AppCraft.Application.Projects;
using AppCraft.Domain;
using Microsoft.EntityFrameworkCore;

namespace AppCraft.Infrastructure.Data;

public class ProjectWriter(AppDbContext db) : IProjectWriter
{
    public Task<Guid?> FindTeamId(Guid userId, CancellationToken ct) =>
        db.TeamMembers
            .Where(m => m.UserId == userId && m.Role != "Viewer")
            .OrderByDescending(m => m.Role == "Owner")
            .Select(m => (Guid?)m.TeamId)
            .FirstOrDefaultAsync(ct);

    public Task<Project?> Find(Guid projectId, Guid userId, CancellationToken ct) =>
        db.Projects.FirstOrDefaultAsync(p => p.Id == projectId &&
            db.TeamMembers.Any(m =>
                m.TeamId == p.TeamId && m.UserId == userId && m.Role != "Viewer"), ct);

    public async Task Add(Project project, CancellationToken ct)
    {
        db.Projects.Add(project);
        await db.SaveChangesAsync(ct);
    }

    public async Task AddCopy(Project copy, Guid sourceId, CancellationToken ct)
    {
        db.Projects.Add(copy);

        var tables = await db.Set<AppTable>()
            .AsNoTracking()
            .Include(t => t.Fields)
            .Where(t => t.ProjectId == sourceId)
            .ToListAsync(ct);

        var oldIds = tables.Select(t => t.Id).ToList();
        var newIds = new Dictionary<Guid, Guid>(); // old table id -> new table id

        foreach (var table in tables)
        {
            var newTable = new AppTable
            {
                ProjectId = copy.Id,
                Name = table.Name,
                CreatedAt = table.CreatedAt,
                Fields = table.Fields.Select(f => new AppField
                {
                    Name = f.Name,
                    Type = f.Type,
                    IsRequired = f.IsRequired,
                    IsUnique = f.IsUnique,
                    MaxLength = f.MaxLength
                }).ToList()
            };

            newIds[table.Id] = newTable.Id;
            db.Set<AppTable>().Add(newTable);
        }

        var links = await db.Set<AppLink>()
            .AsNoTracking()
            .Where(l => oldIds.Contains(l.FromTableId) && oldIds.Contains(l.ToTableId))
            .ToListAsync(ct);

        foreach (var link in links)
        {
            db.Set<AppLink>().Add(new AppLink
            {
                FromTableId = newIds[link.FromTableId],
                ToTableId = newIds[link.ToTableId],
                Type = link.Type
            });
        }

        var pages = await db.Set<AppPage>()
            .AsNoTracking()
            .Where(p => p.ProjectId == sourceId)
            .ToListAsync(ct);

        foreach (var page in pages)
        {
            var layout = page.Layout;

            // point the widgets to the new tables
            foreach (var (oldId, newId) in newIds)
                layout = layout.Replace(oldId.ToString(), newId.ToString());

            db.Set<AppPage>().Add(new AppPage
            {
                ProjectId = copy.Id,
                Name = page.Name,
                Layout = layout,
                CreatedAt = page.CreatedAt
            });
        }

        // saves everything together: all or nothing
        await db.SaveChangesAsync(ct);
    }

    public async Task Delete(Project project, CancellationToken ct)
    {
        db.Projects.Remove(project);
        await db.SaveChangesAsync(ct);
    }
}