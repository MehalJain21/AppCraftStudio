using System.Security.Claims;

namespace AppCraft.Api.Controllers;

public static class UserExtensions
{
    public static Guid UserId(this ClaimsPrincipal user) => Guid.Parse(user.FindFirstValue("sub")!);
}