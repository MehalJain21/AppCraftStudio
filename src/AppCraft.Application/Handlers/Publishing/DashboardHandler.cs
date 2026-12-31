using AppCraft.Application.Pages;

namespace AppCraft.Application.Publishing;

public class DashboardHandler(IPageWriter access, IDashboardReader reader)
    : IQueryHandler<DashboardQuery, Dashboard?>
{
    public async Task<Dashboard?> Handle(DashboardQuery query, CancellationToken ct)
    {
        if (!await access.CanEdit(query.ProjectId, query.UserId, ct))
            return null;

        return await reader.Read(query.ProjectId, ct);
    }
}