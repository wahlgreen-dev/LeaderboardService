using LeaderboardService.Auth;
using LeaderboardService.Data;
using LeaderboardService.DTOs;
using LeaderboardService.Models;
using Microsoft.EntityFrameworkCore;

namespace LeaderboardService.Endpoints;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder admin = app.MapGroup("/admin").AddEndpointFilter<AdminKeyFilter>();

        admin.MapGet("/games", GetGames);
        admin.MapPost("/games", CreateGame);
        admin.MapPatch("/games/{gameSlug}", RenameGame);
        admin.MapPost("/games/{gameSlug}/key", ReplaceApiKey);
        admin.MapPut("/games/{gameSlug}/plays", SetPlayCount);
        admin.MapPut("/games/{gameSlug}/hidden", SetGameHidden);
        admin.MapPost("/games/{gameSlug}/boards", CreateBoards);
        admin.MapPut("/games/{gameSlug}/boards/{boardSlug}/hidden", SetBoardHidden);
        admin.MapDelete("/games/{gameSlug}/boards/{boardSlug}/scores/{playerId}", DeleteScore);
        admin.MapPatch("/games/{gameSlug}/players/{playerId}", RenamePlayer);
        admin.MapDelete("/games/{gameSlug}/players/{playerId}", DeletePlayer);
    }

    private static async Task<IResult> GetGames(LeaderboardDbContext db)
    {
        List<Game> games = await db.Games.OrderBy(game => game.Name).ToListAsync();
        List<AdminGameResponse> response = games.Select(game => new AdminGameResponse(game)).ToList();
        return Results.Ok(response);
    }

    private static async Task<IResult> CreateGame(CreateGameRequest request, LeaderboardDbContext db)
    {
        if (await db.Games.AnyAsync(game => game.Slug == request.Slug))
            return Results.BadRequest($"{request.Slug} already exists");

        string apiKey = ApiKeys.Generate();
        Game game = new(request, ApiKeys.Hash(apiKey));

        db.Games.Add(game);
        await db.SaveChangesAsync();

        CreateGameResponse response = new(game, apiKey);
        return Results.Ok(response);
    }

    private static async Task<IResult> RenameGame(string gameSlug, RenameGameRequest request, LeaderboardDbContext db)
    {
        Game? game = await db.FindGame(gameSlug);
        if (game is null)
            return Results.NotFound();

        game.Name = request.Name;
        await db.SaveChangesAsync();

        AdminGameResponse response = new(game);
        return Results.Ok(response);
    }

    private static async Task<IResult> ReplaceApiKey(string gameSlug, LeaderboardDbContext db)
    {
        Game? game = await db.FindGame(gameSlug);
        if (game is null)
            return Results.NotFound();

        string apiKey = ApiKeys.Generate();
        game.ApiKeyHash = ApiKeys.Hash(apiKey);
        await db.SaveChangesAsync();

        ApiKeyResponse response = new(apiKey);
        return Results.Ok(response);
    }

    private static async Task<IResult> SetPlayCount(string gameSlug, SetPlayCountRequest request, LeaderboardDbContext db)
    {
        Game? game = await db.FindGame(gameSlug);
        if (game is null)
            return Results.NotFound();

        game.PlayCount = request.Count!.Value;
        await db.SaveChangesAsync();

        PlayCountResponse response = new(game.PlayCount);
        return Results.Ok(response);
    }

    private static async Task<IResult> SetGameHidden(string gameSlug, SetHiddenRequest request, LeaderboardDbContext db)
    {
        Game? game = await db.FindGame(gameSlug);
        if (game is null)
            return Results.NotFound();

        game.IsHidden = request.Hidden!.Value;
        await db.SaveChangesAsync();

        HiddenResponse response = new(game.IsHidden);
        return Results.Ok(response);
    }

    private static async Task<IResult> CreateBoards(string gameSlug, CreateBoardsRequest request, LeaderboardDbContext db)
    {
        Game? game = await db.FindGame(gameSlug);
        if (game is null)
            return Results.NotFound();

        List<string> slugs = request.Boards.Select(board => board.Slug).ToList();
        bool hasDuplicates = slugs.Distinct().Count() != slugs.Count;
        if (hasDuplicates)
            return Results.BadRequest("Duplicate slugs");

        List<string> takenSlugs = await db.BoardsFor(game).Select(board => board.Slug).Where(slug => slugs.Contains(slug)).ToListAsync();
        if (takenSlugs.Count > 0)
            return Results.BadRequest($"{string.Join(", ", takenSlugs)} already exists");

        List<Leaderboard> boards = request.Boards.Select(board => new Leaderboard(board, game.Id)).ToList();
        db.Leaderboards.AddRange(boards);
        await db.SaveChangesAsync();

        List<BoardResponse> response = boards.Select(board => new BoardResponse(board)).ToList();
        return Results.Ok(response);
    }

    private static async Task<IResult> SetBoardHidden(string gameSlug, string boardSlug, SetHiddenRequest request, LeaderboardDbContext db)
    {
        Game? game = await db.FindGame(gameSlug);
        if (game is null)
            return Results.NotFound();

        Leaderboard? board = await db.FindBoard(game, boardSlug);
        if (board is null)
            return Results.NotFound();

        board.IsHidden = request.Hidden!.Value;
        await db.SaveChangesAsync();

        HiddenResponse response = new(board.IsHidden);
        return Results.Ok(response);
    }

    private static async Task<IResult> DeleteScore(string gameSlug, string boardSlug, int playerId, LeaderboardDbContext db)
    {
        Game? game = await db.FindGame(gameSlug);
        if (game is null)
            return Results.NotFound();

        Leaderboard? board = await db.FindBoard(game, boardSlug);
        if (board is null)
            return Results.NotFound();

        Score? score = await db.FindScore(board, playerId);
        if (score is null)
            return Results.NotFound();

        db.Scores.Remove(score);
        await db.SaveChangesAsync();
        return Results.Ok();
    }

    private static async Task<IResult> RenamePlayer(string gameSlug, int playerId, RenamePlayerRequest request, LeaderboardDbContext db)
    {
        Game? game = await db.FindGame(gameSlug);
        if (game is null)
            return Results.NotFound();

        Player? player = await db.FindPlayer(game, playerId);
        if (player is null)
            return Results.NotFound();

        player.DisplayName = request.DisplayName;
        await db.SaveChangesAsync();

        AdminPlayerResponse response = new(player);
        return Results.Ok(response);
    }

    private static async Task<IResult> DeletePlayer(string gameSlug, int playerId, LeaderboardDbContext db)
    {
        Game? game = await db.FindGame(gameSlug);
        if (game is null)
            return Results.NotFound();

        Player? player = await db.FindPlayer(game, playerId);
        if (player is null)
            return Results.NotFound();

        db.Players.Remove(player);
        await db.SaveChangesAsync();
        return Results.Ok();
    }
}
