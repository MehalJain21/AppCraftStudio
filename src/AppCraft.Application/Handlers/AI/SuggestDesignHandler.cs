using AppCraft.Application.Commands;
using AppCraft.Application.Interfaces;

namespace AppCraft.Application.Handlers;

public class SuggestDesignHandler(IAiService ai)
{
    public Task<DesignSuggestion> Handle(SuggestDesignCommand command, CancellationToken ct)
    {
        var idea = command.Idea?.Trim() ?? "";

        if (idea.Length is < 5 or > 500)
            throw new InvalidOperationException("Write your idea in 5 to 500 letters.");

        return ai.SuggestDesignAsync(idea, ct);
    }
}