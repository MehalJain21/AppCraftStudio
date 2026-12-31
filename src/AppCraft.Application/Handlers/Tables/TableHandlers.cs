using System.Text.RegularExpressions;
using AppCraft.Domain;

namespace AppCraft.Application.Tables;

public class CreateTableHandler(ITableWriter tables)
    : ICommandHandler<CreateTableCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateTableCommand command, CancellationToken ct)
    {
        var name = command.Name?.Trim() ?? "";

        if (!Regex.IsMatch(name, "^[A-Za-z][A-Za-z0-9_]{0,49}$"))
            return new(default, "Start with a letter. Use only letters, numbers and _.");
        if (!await tables.CanEdit(command.ProjectId, command.UserId, ct))
            return new(default, "You cannot edit this project.");
        if (await tables.NameExists(command.ProjectId, name, ct))
            return new(default, "A table with this name already exists.");

        var table = new AppTable { ProjectId = command.ProjectId, Name = name };
        await tables.Add(table, ct);

        return new(table.Id);
    }
}

public class ListTablesHandler(ITableReader tables)
    : IQueryHandler<ListTablesQuery, IEnumerable<TableItem>>
{
    public Task<IEnumerable<TableItem>> Handle(ListTablesQuery query, CancellationToken ct) =>
        tables.Tables(query.ProjectId, query.UserId, ct);
}