using AppCraft.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace AppCraft.Tests;

public class TestRunnerTests
{
    [Fact]
    public async Task Does_not_run_code_when_setting_is_missing()
    {
        var runner = new TestRunner(new ConfigurationBuilder().Build());

        var report = await runner.Run([], CancellationToken.None);

        Assert.False(runner.Enabled);
        Assert.False(report.Passed);
        Assert.Equal("Running tests is switched off on this server.", report.Log);
    }
}