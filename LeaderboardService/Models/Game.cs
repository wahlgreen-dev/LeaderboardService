using LeaderboardService.DTOs;

namespace LeaderboardService.Models;

public class Game
{
    public int Id { get; set; }
    public string Slug { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string ApiKeyHash { get; set; } = null!;
    public int? SteamAppId { get; set; }
    public long PlayCount { get; set; }
    public bool IsHidden { get; set; }

    private Game() { }

    public Game(CreateGameRequest request, string apiKeyHash)
    {
        Slug = request.Slug;
        Name = request.Name;
        ApiKeyHash = apiKeyHash;
        SteamAppId = request.SteamAppId;
    }
}
