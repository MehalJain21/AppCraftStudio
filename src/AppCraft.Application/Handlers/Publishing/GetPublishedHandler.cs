namespace AppCraft.Application.Publishing;

public class GetPublishedHandler(IVersionReader versions)
    : IQueryHandler<GetPublishedQuery, PublishedVersion?>
{
    public Task<PublishedVersion?> Handle(GetPublishedQuery query, CancellationToken ct) =>
        versions.Latest(query.ProjectId, ct);
}