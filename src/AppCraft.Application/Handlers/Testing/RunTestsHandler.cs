using AppCraft.Application.Code;

namespace AppCraft.Application.Testing;

public class RunTestsHandler(IDesignReader reader, ICodeGenerator generator, ITestRunner runner)
    : ICommandHandler<RunTestsCommand, Result<TestReport>>
{
    public async Task<Result<TestReport>> Handle(RunTestsCommand command, CancellationToken ct)
    {
        var tables = await reader.Read(command.ProjectId, command.UserId, ct);
        var files = generator.Generate(tables);

        if (files.Count == 0)
            return new(default, "Add a table with fields first.");

        return new(await runner.Run(files, ct));
    }
}