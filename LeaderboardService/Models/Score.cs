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

    private Score() { }

    public Score(Leaderboard board, Player player, long value)
    {
        Leaderboard = board;
        Player = player;
        SetValue(value);
    }

    public void SetValue(long value)
    {
        Value = value;
        AchievedAt = DateTime.UtcNow;
    }
}
