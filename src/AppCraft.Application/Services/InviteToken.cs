using System.Security.Cryptography;
using System.Text;

namespace AppCraft.Application.Teams;

public static class InviteToken
{
    public static string Create() => RandomNumberGenerator.GetHexString(64);

    public static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}