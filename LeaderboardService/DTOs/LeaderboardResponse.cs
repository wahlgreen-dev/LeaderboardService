using LeaderboardService.Models;

namespace LeaderboardService.DTOs;

public record LeaderboardResponse(List<LeaderboardEntry> Entries, int Total, LeaderboardEntry? Player);

public record LeaderboardEntry(int Rank, int PlayerId, string DisplayName, long Value, DateTime AchievedAt, string? GameVersion)
{
    public LeaderboardEntry(Score score, int rank) : this(rank, score.PlayerId, score.Player.DisplayName, score.Value, score.AchievedAt, score.GameVersion) { }
}
