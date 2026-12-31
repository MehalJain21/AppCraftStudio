using AppCraft.Application;
using AppCraft.Domain;
using Microsoft.AspNetCore.Identity;

namespace AppCraft.Infrastructure.Auth;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<User> hasher = new();

    public string Hash(string password) => hasher.HashPassword(new User(), password);

    public bool Verify(string hash, string password) =>
        hasher.VerifyHashedPassword(new User(), hash, password) != PasswordVerificationResult.Failed;
}