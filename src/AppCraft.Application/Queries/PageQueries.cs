namespace AppCraft.Application.Pages;

public record ListPagesQuery(Guid UserId, Guid ProjectId);

public record GetPageQuery(Guid UserId, Guid ProjectId, Guid PageId);