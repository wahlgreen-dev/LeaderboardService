namespace LeaderboardService.Models;

public class Leaderboard
{
    public int Id { get; set; }

    public int GameId { get; set; }
    public Game Game { get; set; } = null!;

    public required string Slug { get; set; }
    public required string Name { get; set; }

    public SortOrder SortOrder { get; set; }
    public ScoreFormat Format { get; set; }
}
