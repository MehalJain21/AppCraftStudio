namespace AppCraft.Application.Code;

public class GetCodeHandler(IDesignReader reader, ICodeGenerator generator)
    : IQueryHandler<GetCodeQuery, List<CodeFile>>
{
    public async Task<List<CodeFile>> Handle(GetCodeQuery query, CancellationToken ct)
    {
        var tables = await reader.Read(query.ProjectId, query.UserId, ct);
        return generator.Generate(tables);
    }
}