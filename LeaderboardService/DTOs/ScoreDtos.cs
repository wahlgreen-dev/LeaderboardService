using System.ComponentModel.DataAnnotations;
using LeaderboardService.Models;

namespace LeaderboardService.DTOs;

public record SubmitScoreRequest(PlayerProvider Provider, [Required] string Credential, [Required, StringLength(32)] string DisplayName, [Required] long? Value, [StringLength(32)] string? GameVersion = null);

public record SubmitScoreResponse(int PlayerId, long BestValue, bool IsNewBest, int Rank)
{
    public SubmitScoreResponse(Score score, bool isNewBest, int rank) : this(score.PlayerId, score.Value, isNewBest, rank) { }
}
