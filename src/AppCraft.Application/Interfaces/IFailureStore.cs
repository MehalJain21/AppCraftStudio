using AppCraft.Domain;

namespace AppCraft.Application.Publishing;

public interface IFailureStore
{
    Task Add(PublishFailure failure, CancellationToken ct);
}