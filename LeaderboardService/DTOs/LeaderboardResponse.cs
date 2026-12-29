using LeaderboardService.Models;

namespace LeaderboardService.DTOs;

public record LeaderboardResponse(List<LeaderboardEntry> Entries, LeaderboardEntry? Player);

public record LeaderboardEntry(int Rank, int PlayerId, string DisplayName, long Value, DateTime AchievedAt)
{
    public LeaderboardEntry(Score score, int rank) : this(rank, score.PlayerId, score.Player.DisplayName, score.Value, score.AchievedAt) { }
}
