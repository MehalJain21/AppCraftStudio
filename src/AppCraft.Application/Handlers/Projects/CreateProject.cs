using AppCraft.Domain;

namespace AppCraft.Application.Projects;

public class CreateProjectHandler(IProjectWriter projects)
    : ICommandHandler<CreateProjectCommand, Result<Guid?>>
{
    public async Task<Result<Guid?>> Handle(CreateProjectCommand command, CancellationToken ct)
    {
        var name = command.Name?.Trim() ?? "";
        if (name.Length is 0 or > 80) return new(null, "Name must be 1 to 80 characters.");

        var teamId = await projects.FindTeamId(command.UserId, ct);
        if (teamId is null) return new(null, "You are not allowed to create projects.");

        var project = new Project
        {
            TeamId = teamId.Value,
            CreatedBy = command.UserId,
            Name = name,
            Description = command.Description?.Trim(),
            IsTemplate = command.IsTemplate
        };

        await projects.Add(project, ct);
        return new(project.Id);
    }
}