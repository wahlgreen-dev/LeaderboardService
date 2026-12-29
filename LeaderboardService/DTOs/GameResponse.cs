using LeaderboardService.Models;

namespace LeaderboardService.DTOs;

public record GameResponse(string Slug, string Name, long PlayCount, List<BoardResponse> Boards)
{
    public GameResponse(Game game, List<Leaderboard> boards) : this(game.Slug, game.Name, game.PlayCount, boards.Select(board => new BoardResponse(board)).ToList()) { }
}
