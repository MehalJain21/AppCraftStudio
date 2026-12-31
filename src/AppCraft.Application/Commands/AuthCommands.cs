namespace AppCraft.Application.Auth;

public record RegisterCommand(string Name, string Email, string Password);

public record LoginCommand(string Email, string Password);

public record AuthResponse(string Token, string Name, string Email);