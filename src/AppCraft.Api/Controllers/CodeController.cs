using System.IO.Compression;
using AppCraft.Api.Contracts;
using AppCraft.Application;
using AppCraft.Application.Code;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/projects/{projectId:guid}/code")]
public class CodeController(
    IQueryHandler<GetCodeQuery, List<CodeFile>> handler) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(Guid projectId, CancellationToken ct) =>
        Ok(await handler.Handle(new(User.UserId(), projectId), ct));

    [HttpGet("zip")]
    public async Task<IActionResult> Zip(Guid projectId, CancellationToken ct)
    {
        var files = await handler.Handle(new(User.UserId(), projectId), ct);
        if (files.Count == 0) return NotFound(new { error = "No code to download." });

        using var stream = new MemoryStream();

        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var file in files)
            {
                using var writer = new StreamWriter(zip.CreateEntry(file.Path).Open());
                writer.Write(file.Content);
            }
        }

        return File(stream.ToArray(), "application/zip", "generated-code.zip");
    }
}