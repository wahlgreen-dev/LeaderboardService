using System.Security.Cryptography;
using System.Text;

namespace LeaderboardService.Auth;

public static class ApiKeys
{
    public static string Generate()
    {
        byte[] randomBytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToHexString(randomBytes);
    }

    public static string Hash(string apiKey)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(apiKey));
        return Convert.ToHexString(hash);
    }

    public static bool Matches(string apiKey, string expectedHash)
    {
        byte[] actual = Encoding.UTF8.GetBytes(Hash(apiKey));
        byte[] expected = Encoding.UTF8.GetBytes(expectedHash);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
