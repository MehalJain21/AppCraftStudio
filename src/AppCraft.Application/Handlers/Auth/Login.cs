namespace AppCraft.Application.Auth;

public class LoginHandler(IUserReader users, IPasswordService passwords, ITokenService tokens)
    : ICommandHandler<LoginCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(LoginCommand command, CancellationToken ct)
    {
        var email = command.Email?.Trim().ToLowerInvariant() ?? "";
        var user = await users.FindByEmail(email, ct);

        if (user is null || !passwords.Verify(user.PasswordHash, command.Password ?? ""))
            return new(null, "Wrong email or password.");

        var token = tokens.Create(user.Id, user.Name, user.Email);
        return new(new AuthResponse(token, user.Name, user.Email));
    }
}