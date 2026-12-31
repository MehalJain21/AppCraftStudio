namespace AppCraft.Application.Code;

public record FieldDesign(string Name, string Type, bool IsRequired, int? MaxLength, bool IsUnique = false);
public record TableDesign(string Name, List<FieldDesign> Fields, List<string>? Parents = null);
public record CodeFile(string Path, string Content);

public interface IDesignReader
{
    Task<List<TableDesign>> Read(Guid projectId, Guid userId, CancellationToken ct);
}

public interface ICodeGenerator
{
    List<CodeFile> Generate(List<TableDesign> tables);
}