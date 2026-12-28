using System.ComponentModel.DataAnnotations;
using LeaderboardService.Models;

namespace LeaderboardService.DTOs;

public record CreateGameRequest(
    [Required, StringLength(64), RegularExpression(SlugRules.Pattern)] string Slug,
    [Required, StringLength(100)] string Name,
    int? SteamAppId);

public record CreateGameResponse(int Id, string Slug, string Name, string ApiKey)
{
    public CreateGameResponse(Game game, string apiKey) : this(game.Id, game.Slug, game.Name, apiKey) { }
}

public record CreateBoardRequest(
    [Required, StringLength(64), RegularExpression(SlugRules.Pattern)] string Slug,
    [Required, StringLength(100)] string Name,
    [Required] SortOrder? SortOrder,
    ScoreFormat Format = ScoreFormat.Number);

public record CreateBoardsRequest(
    [Required, MinLength(1)] List<CreateBoardRequest> Boards);

public record BoardResponse(int Id, string Slug, string Name, SortOrder SortOrder, ScoreFormat Format)
{
    public BoardResponse(Leaderboard board) : this(board.Id, board.Slug, board.Name, board.SortOrder, board.Format) { }
}

public static class SlugRules
{
    public const string Pattern = "^[a-z0-9]+(-[a-z0-9]+)*$";
}
