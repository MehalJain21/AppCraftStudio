namespace AppCraft.Application.Projects;

public class ListProjectsHandler(IProjectReader projects)
    : IQueryHandler<ListProjectsQuery, IEnumerable<ProjectItem>>
{
    public Task<IEnumerable<ProjectItem>> Handle(ListProjectsQuery query, CancellationToken ct) =>
        projects.List(query.UserId, query.Templates, ct);
}