using System.Security.Cryptography;
using System.Text;

namespace LeaderboardService.Auth;

public static class ApiKeys
{
    public static string Generate() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    public static string Hash(string apiKey) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(apiKey)));

    public static bool Matches(string apiKey, string expectedHash) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(Hash(apiKey)), Encoding.UTF8.GetBytes(expectedHash));
}