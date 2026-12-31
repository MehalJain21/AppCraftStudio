using AppCraft.Domain;

namespace AppCraft.Application.Projects;

public class CopyProjectHandler(IProjectWriter projects)
    : ICommandHandler<CopyProjectCommand, Result<Guid?>>
{
    public async Task<Result<Guid?>> Handle(CopyProjectCommand command, CancellationToken ct)
    {
        var source = await projects.Find(command.ProjectId, command.UserId, ct);
        if (source is null) return new(null, "Project not found.");

        var copy = new Project
        {
            TeamId = source.TeamId,
            CreatedBy = command.UserId,
            Name = $"{source.Name} (copy)",
            Description = source.Description
        };

        await projects.AddCopy(copy, source.Id, ct);
        return new(copy.Id);
    }
}