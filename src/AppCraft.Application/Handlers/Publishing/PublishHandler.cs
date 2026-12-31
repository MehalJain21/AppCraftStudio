using System.Text.Json;
using AppCraft.Application.Code;
using AppCraft.Application.Pages;
using AppCraft.Application.Tables;
using AppCraft.Application.Testing;
using AppCraft.Domain;

namespace AppCraft.Application.Publishing;

public class PublishHandler(
    IPageWriter access,
    IPageReader pages,
    ITableReader tables,
    IDesignReader design,
    ICodeGenerator generator,
    ITestRunner runner,
    IVersionStore versions,
    IFailureStore failures)
    : ICommandHandler<PublishCommand, Result<int>>
{
    public async Task<Result<int>> Handle(PublishCommand command, CancellationToken ct)
    {
        var (userId, projectId, log) = command;

        if (!await access.CanEdit(projectId, userId, ct))
            return new(default, "You cannot publish this project.");

        await log("Reading your design...");
        var designTables = await design.Read(projectId, userId, ct);
        var pageList = (await pages.Pages(projectId, userId, ct)).ToList();

        if (pageList.Count == 0)
            return new(default, "Add a page first.");

        await log("Generating code...");
        var files = generator.Generate(designTables);

        if (files.Count == 0)
            return new(default, "Add a table with fields first.");

        await log($"Created {files.Count} files.");
        await log("Running tests...");
        var report = await runner.Run(files, ct);

        foreach (var test in report.Results)
            await log($"{(test.Passed ? "PASS" : "FAIL")}  {test.Name}");

        if (!report.Passed)
        {
            if (report.Results.Count == 0) await log(report.Log);

            var message = string.Join("\n", report.Results
                .Where(t => !t.Passed)
                .Select(t => $"{t.Name}: {t.Error}"));

            if (message.Length == 0) message = report.Log;
            if (message.Length > 2000) message = message[^2000..];

            await failures.Add(new PublishFailure { ProjectId = projectId, Message = message }, ct);

            return new(default, "Publish blocked because tests failed.");
        }

        await log("Saving version...");
        var savedPages = new List<object>();

        foreach (var item in pageList)
        {
            var page = await pages.Page(projectId, item.Id, userId, ct);
            if (page is null) continue;

            savedPages.Add(new
            {
                page.Id,
                page.Name,
                Layout = JsonSerializer.Deserialize<JsonElement>(page.Layout)
            });
        }

        var snapshot = JsonSerializer.Serialize(new
        {
            Pages = savedPages,
            Tables = await tables.Tables(projectId, userId, ct),
            Design = designTables
        }, JsonSerializerOptions.Web);

        return new(await versions.Add(projectId, snapshot, ct));
    }
}