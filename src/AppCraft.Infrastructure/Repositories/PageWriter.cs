using AppCraft.Application.Pages;
using AppCraft.Domain;
using Microsoft.EntityFrameworkCore;

namespace AppCraft.Infrastructure.Data;

public class PageWriter(AppDbContext db) : IPageWriter
{
    public Task<bool> CanEdit(Guid projectId, Guid userId, CancellationToken ct) =>
        db.Projects.AnyAsync(p => p.Id == projectId && db.TeamMembers.Any(
            m => m.TeamId == p.TeamId && m.UserId == userId && m.Role != "Viewer"), ct);

    public Task<bool> NameExists(Guid projectId, string name, CancellationToken ct) =>
        db.AppPages.AnyAsync(
            p => p.ProjectId == projectId && p.Name.ToLower() == name.ToLower(), ct);

    public async Task Add(AppPage page, CancellationToken ct)
    {
        db.AppPages.Add(page);
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> SaveLayout(Guid projectId, Guid pageId, string layout, CancellationToken ct) =>
        await db.AppPages
            .Where(p => p.Id == pageId && p.ProjectId == projectId)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.Layout, layout), ct) > 0;

    public async Task<bool> Delete(Guid projectId, Guid pageId, CancellationToken ct) =>
        await db.AppPages
            .Where(p => p.Id == pageId && p.ProjectId == projectId)
            .ExecuteDeleteAsync(ct) > 0;
}