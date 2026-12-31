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

    public async Task Delete(Project project, CancellationToken ct)
    {
        db.Projects.Remove(project);
        await db.SaveChangesAsync(ct);
    }
}