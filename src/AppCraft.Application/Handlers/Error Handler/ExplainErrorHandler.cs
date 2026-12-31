using AppCraft.Application.Commands;
using AppCraft.Application.Interfaces;

namespace AppCraft.Application.Handlers;

public class ExplainErrorHandler(IAiService ai)
{
    public Task<string> Handle(ExplainErrorCommand command, CancellationToken ct)
    {
        var text = command.ErrorText?.Trim() ?? "";

        if (text.Length == 0)
            throw new InvalidOperationException("There is no error to explain.");

        // keep only the end of very long errors
        if (text.Length > 4000) text = text[^4000..];

        return ai.ExplainErrorAsync(text, ct);
    }
}