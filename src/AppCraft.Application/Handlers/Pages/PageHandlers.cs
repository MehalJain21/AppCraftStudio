using System.Text.Json;
using System.Text.RegularExpressions;
using AppCraft.Domain;

namespace AppCraft.Application.Pages;

public class CreatePageHandler(IPageWriter pages)
    : ICommandHandler<CreatePageCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreatePageCommand command, CancellationToken ct)
    {
        var name = command.Name?.Trim() ?? "";

        if (!Regex.IsMatch(name, "^[A-Za-z][A-Za-z0-9 _]{0,49}$"))
            return new(default, "Start with a letter. Use only letters, numbers, spaces and _.");
        if (!await pages.CanEdit(command.ProjectId, command.UserId, ct))
            return new(default, "You cannot edit this project.");
        if (await pages.NameExists(command.ProjectId, name, ct))
            return new(default, "A page with this name already exists.");

        var page = new AppPage { ProjectId = command.ProjectId, Name = name };
        await pages.Add(page, ct);

        return new(page.Id);
    }
}

public class SaveLayoutHandler(IPageWriter pages)
    : ICommandHandler<SaveLayoutCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(SaveLayoutCommand command, CancellationToken ct)
    {
        if (command.Layout.ValueKind != JsonValueKind.Array)
            return new(default, "Layout must be a list.");

        var layout = command.Layout.GetRawText();

        if (layout.Length > 100_000)
            return new(default, "This page is too big.");
        if (!await pages.CanEdit(command.ProjectId, command.UserId, ct))
            return new(default, "You cannot edit this project.");
        if (!await pages.SaveLayout(command.ProjectId, command.PageId, layout, ct))
            return new(default, "Page not found.");

        return new(true);
    }
}

public class DeletePageHandler(IPageWriter pages)
    : ICommandHandler<DeletePageCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(DeletePageCommand command, CancellationToken ct)
    {
        if (!await pages.CanEdit(command.ProjectId, command.UserId, ct))
            return new(default, "You cannot edit this project.");
        if (!await pages.Delete(command.ProjectId, command.PageId, ct))
            return new(default, "Page not found.");

        return new(true);
    }
}

public class ListPagesHandler(IPageReader pages)
    : IQueryHandler<ListPagesQuery, IEnumerable<PageItem>>
{
    public Task<IEnumerable<PageItem>> Handle(ListPagesQuery query, CancellationToken ct) =>
        pages.Pages(query.ProjectId, query.UserId, ct);
}

public class GetPageHandler(IPageReader pages)
    : IQueryHandler<GetPageQuery, PageDetail?>
{
    public Task<PageDetail?> Handle(GetPageQuery query, CancellationToken ct) =>
        pages.Page(query.ProjectId, query.PageId, query.UserId, ct);
}