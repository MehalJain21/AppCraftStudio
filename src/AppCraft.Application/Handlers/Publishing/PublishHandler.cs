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
    IFailureStore failures,
    IQueryHandler<RehearsalQuery, Result<RehearsalReport>> rehearsal)
    : ICommandHandler<PublishCommand, Result<int>>
{
    public async Task<Result<int>> Handle(PublishCommand command, CancellationToken ct)
    {
        var (userId, projectId, log, force) = command;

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
               if (runner.Enabled)
        {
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

                await SaveFailure(projectId, message, ct);
                return new(default, "Publish blocked because tests failed.");
            }
        }
        else
        {
            await log("SKIPPED  Tests are switched off on this server.");
        }
        await log("Running Rebuild Rehearsal...");
        var (check, checkError) = await rehearsal.Handle(new RehearsalQuery(userId, projectId), ct);

        if (check is null)
            return new(default, checkError ?? "Rehearsal could not run.");

        var (total, failed, problems) = check;
        await log($"Replayed {total} old actions. {failed} would fail.");

        if (failed > 0)
        {
            var lines = new List<string>();

            foreach (var (tableName, issue, fix, count) in problems)
            {
                var line = $"{tableName}: {issue} Fix: {fix} ({count} times)";
                lines.Add(line);
                await log($"FAIL  {line}");
            }

            if (!force)
            {
                await SaveFailure(projectId, string.Join("\n", lines), ct);
                return new(default, "Publish blocked because Rebuild Rehearsal found problems.");
            }

            await log("Publishing anyway, as you asked.");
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

    private async Task SaveFailure(Guid projectId, string message, CancellationToken ct)
    {
        if (message.Length > 2000) message = message[^2000..];

        await failures.Add(new PublishFailure { ProjectId = projectId, Message = message }, ct);
    }
}