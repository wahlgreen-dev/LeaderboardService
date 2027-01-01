using System.ComponentModel.DataAnnotations;
using LeaderboardService.Models;

namespace LeaderboardService.DTOs;

public record CreateGameRequest([Required, StringLength(64), RegularExpression(SlugRules.Pattern)] string Slug, [Required, StringLength(100)] string Name, int? SteamAppId);

public record CreateGameResponse(int Id, string Slug, string Name, string ApiKey)
{
    public CreateGameResponse(Game game, string apiKey) : this(game.Id, game.Slug, game.Name, apiKey) { }
}

public record RenameGameRequest([Required, StringLength(100)] string Name);

public record SetPlayCountRequest([Required, Range(0, int.MaxValue)] int? Count);

public record SetHiddenRequest([Required] bool? Hidden);

public record HiddenResponse(bool Hidden);

public record RenamePlayerRequest([Required, StringLength(32)] string DisplayName);

public record AdminPlayerResponse(int Id, string DisplayName)
{
    public AdminPlayerResponse(Player player) : this(player.Id, player.DisplayName) { }
}

public record ApiKeyResponse(string ApiKey);

public record AdminGameResponse(int Id, string Slug, string Name, int? SteamAppId, long PlayCount, bool Hidden)
{
    public AdminGameResponse(Game game) : this(game.Id, game.Slug, game.Name, game.SteamAppId, game.PlayCount, game.IsHidden) { }
}

public record CreateBoardRequest([Required, StringLength(64), RegularExpression(SlugRules.Pattern)] string Slug, [Required, StringLength(100)] string Name, [Required] SortOrder? SortOrder, ScoreFormat Format = ScoreFormat.Number);

public record CreateBoardsRequest([Required, MinLength(1)] List<CreateBoardRequest> Boards);

public record BoardResponse(int Id, string Slug, string Name, SortOrder SortOrder, ScoreFormat Format)
{
    public BoardResponse(Leaderboard board) : this(board.Id, board.Slug, board.Name, board.SortOrder, board.Format) { }
}

public static class SlugRules
{
    public const string Pattern = "^[a-z0-9]+(-[a-z0-9]+)*$";
}
