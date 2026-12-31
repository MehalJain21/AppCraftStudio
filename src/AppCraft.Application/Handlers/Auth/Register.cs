using AppCraft.Domain;

namespace AppCraft.Application.Auth;

public class RegisterHandler(IUserWriter users, IPasswordService passwords, ITokenService tokens)
    : ICommandHandler<RegisterCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(RegisterCommand command, CancellationToken ct)
    {
        var name = command.Name?.Trim() ?? "";
        var email = command.Email?.Trim().ToLowerInvariant() ?? "";
        var password = command.Password ?? "";

        if (name.Length == 0) return new(null, "Name is required.");
        if (!email.Contains('@')) return new(null, "Enter a valid email.");
        if (password.Length < 8) return new(null, "Password needs at least 8 characters.");

        var user = new User { Name = name, Email = email, PasswordHash = passwords.Hash(password) };
        var team = new Team { Name = $"{name}'s team" };
        var member = new TeamMember { TeamId = team.Id, UserId = user.Id, Role = "Owner" };

        if (!await users.Add(user, team, member, ct))
            return new(null, "This email is already registered.");

        return new(new AuthResponse(tokens.Create(user.Id, name, email), name, email));
    }
}