namespace LeaderboardService.Models;

public class Player
{
    public int Id { get; set; }

    public int GameId { get; set; }
    public Game Game { get; set; } = null!;

    public PlayerProvider Provider { get; set; }
    public required string ExternalId { get; set; }
    public required string DisplayName { get; set; }
}
