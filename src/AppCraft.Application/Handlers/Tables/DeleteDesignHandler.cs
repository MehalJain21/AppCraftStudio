namespace AppCraft.Application.Tables;

public class DeleteDesignHandler(IDesignRemover remover)
    : ICommandHandler<DeleteDesignCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(DeleteDesignCommand command, CancellationToken ct) =>
        await remover.Remove(command.Kind, command.Id, command.UserId, ct)
            ? new(true)
            : new(false, "Not found, or you cannot edit it.");
}