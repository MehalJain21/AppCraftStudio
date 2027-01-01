using AppCraft.Application.Code;

namespace AppCraft.Application.Testing;

public record TestCaseResult(string Name, bool Passed, string? Error);

public record TestReport(bool Passed, List<TestCaseResult> Results, string Log);

public interface ITestRunner
{
    bool Enabled => true;

    Task<TestReport> Run(List<CodeFile> files, CancellationToken ct);
}