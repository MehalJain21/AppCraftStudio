using System.Security.Claims;
using System.Text;
using AppCraft.Application;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace AppCraft.Infrastructure.Auth;

public class TokenService(IConfiguration config) : ITokenService
{
    public string Create(Guid userId, string name, string email)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim("sub", userId.ToString()),
                new Claim("name", name),
                new Claim("email", email)
            ]),
            Issuer = "AppCraft",
            Audience = "AppCraft",
            Expires = DateTime.UtcNow.AddHours(2),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        });
    }
}