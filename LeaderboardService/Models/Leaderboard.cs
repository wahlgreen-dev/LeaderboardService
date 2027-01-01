using LeaderboardService.DTOs;

namespace LeaderboardService.Models;

public class Leaderboard
{
    public int Id { get; set; }

    public int GameId { get; set; }
    public Game Game { get; set; } = null!;

    public string Slug { get; set; } = null!;
    public string Name { get; set; } = null!;

    public SortOrder SortOrder { get; set; }
    public ScoreFormat Format { get; set; }
    public bool IsHidden { get; set; }

    private Leaderboard() { }

    public Leaderboard(CreateBoardRequest request, int gameId)
    {
        GameId = gameId;
        Slug = request.Slug;
        Name = request.Name;
        SortOrder = request.SortOrder!.Value;
        Format = request.Format;
    }

    public bool IsBetter(long value, long currentBest)
    {
        if (SortOrder == SortOrder.Ascending)
            return value < currentBest;

        return value > currentBest;
    }
}
