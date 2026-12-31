using AppCraft.Application.Publishing;
using AppCraft.Domain;

namespace AppCraft.Infrastructure.Data;

public class FailureStore(AppDbContext db) : IFailureStore
{
    public async Task Add(PublishFailure failure, CancellationToken ct)
    {
        db.PublishFailures.Add(failure);
        await db.SaveChangesAsync(ct);
    }
}