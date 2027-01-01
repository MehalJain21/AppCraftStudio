using System.Diagnostics;
using System.Xml.Linq;
using AppCraft.Application.Code;
using AppCraft.Application.Testing;
using Microsoft.Extensions.Configuration;

namespace AppCraft.Infrastructure.Data;

public class TestRunner(IConfiguration config) : ITestRunner
{
    // off unless the setting says "true"
    public bool Enabled => string.Equals(
        config["Testing:RunGeneratedCode"], "true", StringComparison.OrdinalIgnoreCase);

    public async Task<TestReport> Run(List<CodeFile> files, CancellationToken ct)
    {
        if (!Enabled)
            return new(false, [], "Running tests is switched off on this server.");

        var folder = Path.Combine(Path.GetTempPath(), "appcraft-" + Guid.NewGuid().ToString("N"));

        try
        {
            // write the generated code (React files are not needed)
            foreach (var (path, content) in files)
            {
                if (path.StartsWith("client/")) continue;

                var fullPath = Path.Combine(folder, path);
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
                await File.WriteAllTextAsync(fullPath, content, ct);
            }

            var log = await RunDotnetTest(folder, ct);
            var resultFile = Path.Combine(folder, "results", "results.trx");

            // no result file means the code did not build
            if (!File.Exists(resultFile))
                return new(false, [], log);

            XNamespace ns = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010";

            var results = XDocument.Load(resultFile)
                .Descendants(ns + "UnitTestResult")
                .Select(r => new TestCaseResult(
                    (string)r.Attribute("testName")!,
                    (string?)r.Attribute("outcome") == "Passed",
                    r.Descendants(ns + "Message").FirstOrDefault()?.Value))
                .OrderBy(r => r.Name)
                .ToList();

            return new(results.Count > 0 && results.All(r => r.Passed), results, log);
        }
        finally
        {
            try { Directory.Delete(folder, true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static async Task<string> RunDotnetTest(string folder, CancellationToken ct)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = folder,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        string[] args =
        [
            "test", "Tests", "-p:UseAppHost=false", "-p:UseSharedCompilation=false",
            "-nodeReuse:false", "--logger", "trx;LogFileName=results.trx",
            "--results-directory", "results"
        ];

        foreach (var arg in args) start.ArgumentList.Add(arg);

        using var process = Process.Start(start)!;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromMinutes(3));

        var output = process.StandardOutput.ReadToEndAsync(timeout.Token);
        var errors = process.StandardError.ReadToEndAsync(timeout.Token);

        try
        {
            await process.WaitForExitAsync(timeout.Token);
            var log = await output + await errors;

            // send only the last part
            return log.Length > 4000 ? log[^4000..] : log;
        }
        catch (OperationCanceledException)
        {
            process.Kill(true);
            return "Tests took too long and were stopped.";
        }
    }
}