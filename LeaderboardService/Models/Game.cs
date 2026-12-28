namespace LeaderboardService.Models;

public class Game
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public required string Name { get; set; }
    public required string ApiKeyHash { get; set; }
    public int? SteamAppId { get; set; }
} 