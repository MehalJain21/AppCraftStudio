using AppCraft.Domain;

namespace AppCraft.Application.Tables;

public class CreateLinkHandler(ILinkWriter links, ITableWriter tables)
    : ICommandHandler<CreateLinkCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateLinkCommand command, CancellationToken ct)
    {
        var (from, to) = (command.FromTableId, command.ToTableId);

        if (command.Type is not ("OneToMany" or "ManyToMany"))
            return new(default, "Choose a link type.");
        if (from == to)
            return new(default, "Choose two different tables.");
        if (!await tables.CanEdit(command.ProjectId, command.UserId, ct))
            return new(default, "You cannot edit this project.");
        if (!await links.TablesInProject(command.ProjectId, from, to, ct))
            return new(default, "Both tables must be in this project.");
        if (await links.Exists(from, to, ct))
            return new(default, "These tables are already linked.");

        var link = new AppLink { FromTableId = from, ToTableId = to, Type = command.Type };
        await links.Add(link, ct);

        return new(link.Id);
    }
}

public class ListLinksHandler(ILinkReader links)
    : IQueryHandler<ListLinksQuery, IEnumerable<LinkItem>>
{
    public Task<IEnumerable<LinkItem>> Handle(ListLinksQuery query, CancellationToken ct) =>
        links.Links(query.ProjectId, query.UserId, ct);
}