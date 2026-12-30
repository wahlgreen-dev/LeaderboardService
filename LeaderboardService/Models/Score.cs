namespace LeaderboardService.Models;

public class Score
{
    public long Id { get; set; }

    public int LeaderboardId { get; set; }
    public Leaderboard Leaderboard { get; set; } = null!;

    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;

    public long Value { get; set; }
    public DateTime AchievedAt { get; set; }
    public string? GameVersion { get; set; }

    private Score() { }

    public Score(Leaderboard board, Player player, long value, string? gameVersion)
    {
        Leaderboard = board;
        Player = player;
        SetValue(value, gameVersion);
    }

    public void SetValue(long value, string? gameVersion)
    {
        Value = value;
        AchievedAt = DateTime.UtcNow;
        GameVersion = gameVersion;
    }
}
