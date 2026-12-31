namespace AppCraft.Application.Projects;

public class DeleteProjectHandler(IProjectWriter projects)
    : ICommandHandler<DeleteProjectCommand, bool>
{
    public async Task<bool> Handle(DeleteProjectCommand command, CancellationToken ct)
    {
        var project = await projects.Find(command.ProjectId, command.UserId, ct);
        if (project is null) return false;

        await projects.Delete(project, ct);
        return true;
    }
}