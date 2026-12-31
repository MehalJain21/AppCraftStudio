using AppCraft.Application.Commands;
using AppCraft.Application.Handlers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppCraft.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/ai")]
public class AiController(SuggestDesignHandler suggest, ExplainErrorHandler explain) : ControllerBase
{
    [HttpPost("suggest")]
    public async Task<IActionResult> Suggest(SuggestDesignCommand command, CancellationToken ct)
    {
        try
        {
            return Ok(await suggest.Handle(command, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("explain")]
    public async Task<IActionResult> Explain(ExplainErrorCommand command, CancellationToken ct)
    {
        try
        {
            return Ok(new { explanation = await explain.Handle(command, ct) });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}