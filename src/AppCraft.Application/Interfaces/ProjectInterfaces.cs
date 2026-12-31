using AppCraft.Domain;

namespace AppCraft.Application.Projects;

public record ProjectItem(Guid Id, string Name, string? Description, bool IsTemplate, DateTime UpdatedAt);

public interface IProjectReader
{
    Task<IEnumerable<ProjectItem>> List(Guid userId, bool templates, CancellationToken ct);
}

public interface IProjectWriter
{
    // team where this user is Owner or Editor
    Task<Guid?> FindTeamId(Guid userId, CancellationToken ct);

    // project this user is allowed to change
    Task<Project?> Find(Guid projectId, Guid userId, CancellationToken ct);

    Task Add(Project project, CancellationToken ct);

    // save the new project with a copy of the old project's design
    Task AddCopy(Project copy, Guid sourceId, CancellationToken ct);

    Task Delete(Project project, CancellationToken ct);
}