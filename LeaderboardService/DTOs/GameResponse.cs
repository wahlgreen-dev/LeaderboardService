using LeaderboardService.Models;

namespace LeaderboardService.DTOs;

public record GameResponse(string Slug, string Name, List<BoardResponse> Boards)
{
    public GameResponse(Game game, List<Leaderboard> boards) : this(game.Slug, game.Name, boards.Select(board => new BoardResponse(board)).ToList()) { }
}
