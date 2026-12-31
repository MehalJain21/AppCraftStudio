namespace AppCraft.Application.Interfaces;

public record SuggestedField(string Name, string Type, bool Required);
public record SuggestedTable(string Name, List<SuggestedField> Fields);
public record DesignSuggestion(List<SuggestedTable> Tables, List<string> Pages);

public interface IAiService
{
    Task<DesignSuggestion> SuggestDesignAsync(string idea, CancellationToken ct);

    Task<string> ExplainErrorAsync(string errorText, CancellationToken ct);
}