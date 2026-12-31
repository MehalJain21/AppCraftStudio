using AppCraft.Domain;

namespace AppCraft.Application;

public interface ICommandHandler<in TCommand, TResult>
{
    Task<TResult> Handle(TCommand command, CancellationToken ct);
}

public record Result<T>(T? Value, string? Error = null);

public record UserLogin(Guid Id, string Name, string Email, string PasswordHash);

public interface IUserReader
{
    Task<UserLogin?> FindByEmail(string email, CancellationToken ct);
}

public interface IUserWriter
{
    // returns false if the email is already used
    Task<bool> Add(User user, Team team, TeamMember member, CancellationToken ct);
}

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string hash, string password);
}

public interface ITokenService
{
    string Create(Guid userId, string name, string email);
}

public interface IQueryHandler<in TQuery, TResult>
{
    Task<TResult> Handle(TQuery query, CancellationToken ct);
}