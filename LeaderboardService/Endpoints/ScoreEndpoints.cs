using LeaderboardService.Auth;
using LeaderboardService.Data;
using LeaderboardService.DTOs;
using LeaderboardService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace LeaderboardService.Endpoints;

public static class ScoreEndpoints
{
    public static void MapScoreEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", GetGames);
        app.MapPost("/{gameSlug}/{boardSlug}", SubmitScore).RequireRateLimiting(RateLimits.Submit);
        app.MapGet("/{gameSlug}", GetGame);
        app.MapPost("/{gameSlug}/plays", AddPlays).RequireRateLimiting(RateLimits.Submit);
        app.MapGet("/{gameSlug}/{boardSlug}", GetTopScores);
        app.MapGet("/{gameSlug}/{boardSlug}/around/{playerId}", GetScoresAroundPlayer);
    }

    private static async Task<IResult> SubmitScore(string gameSlug, string boardSlug, [FromHeader(Name = "Api-Key")] string? apiKey, SubmitScoreRequest request, LeaderboardDbContext db)
    {
        Game? game = await db.FindGame(gameSlug);
        if (game is null)
            return Results.NotFound();

        if (apiKey is null || !ApiKeys.Matches(apiKey, game.ApiKeyHash))
            return Results.Unauthorized();

        Leaderboard? board = await db.FindBoard(game, boardSlug);
        if (board is null)
            return Results.NotFound();

        if (request.Provider != PlayerProvider.Guest)
            return Results.BadRequest("Only guests are supported");

        if (!Guid.TryParse(request.Credential, out Guid guestId))
            return Results.BadRequest("Invalid credential");

        long value = request.Value!.Value;
        string externalId = guestId.ToString();

        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

        Player? player = await db.FindPlayer(game, request.Provider, externalId);
        if (player is null)
        {
            player = new Player(request, externalId, game.Id);
            db.Players.Add(player);
        }

        player.DisplayName = request.DisplayName;

        Score? score = await db.FindScore(board, player.Id);
        bool isNewBest = score is null || board.IsBetter(value, score.Value);
        if (score is null)
        {
            score = new Score(board, player, value, request.GameVersion);
            db.Scores.Add(score);
        }
        else if (isNewBest)
            score.SetValue(value, request.GameVersion);

        await db.SaveChangesAsync();
        int rank = await db.GetRank(board, score);
        await transaction.CommitAsync();

        SubmitScoreResponse response = new(score, isNewBest, rank);
        return Results.Ok(response);
    }

    private static async Task<IResult> GetGames(LeaderboardDbContext db)
    {
        List<Game> games = await db.Games.Where(game => !game.IsHidden).OrderBy(game => game.Name).ToListAsync();
        List<GameListItem> response = games.Select(game => new GameListItem(game)).ToList();
        return Results.Ok(response);
    }

    private static async Task<IResult> GetGame(string gameSlug, LeaderboardDbContext db)
    {
        Game? game = await db.FindGame(gameSlug);
        if (game is null)
            return Results.NotFound();

        List<Leaderboard> boards = await db.BoardsFor(game).Where(board => !board.IsHidden).OrderBy(board => board.Id).ToListAsync();
        GameResponse response = new(game, boards);
        return Results.Ok(response);
    }

    private static async Task<IResult> AddPlays(string gameSlug, [FromHeader(Name = "Api-Key")] string? apiKey, AddPlaysRequest? request, LeaderboardDbContext db)
    {
        Game? game = await db.FindGame(gameSlug);
        if (game is null)
            return Results.NotFound();

        if (apiKey is null || !ApiKeys.Matches(apiKey, game.ApiKeyHash))
            return Results.Unauthorized();

        int amount = request?.Amount ?? 1;
        long playCount = await db.AddPlays(game.Id, amount);

        PlayCountResponse response = new(playCount);
        return Results.Ok(response);
    }

    private static async Task<IResult> GetTopScores(string gameSlug, string boardSlug, LeaderboardDbContext db, int limit = 10, int offset = 0, string? search = null, int? playerId = null)
    {
        Game? game = await db.FindGame(gameSlug);
        if (game is null)
            return Results.NotFound();

        Leaderboard? board = await db.FindBoard(game, boardSlug);
        if (board is null)
            return Results.NotFound();

        limit = Math.Clamp(limit, 1, 100);
        offset = Math.Max(0, offset);

        List<LeaderboardEntry> entries;
        int total;
        if (string.IsNullOrWhiteSpace(search))
        {
            entries = await db.GetEntries(board, offset, limit);
            total = await db.ScoresFor(board).CountAsync();
        }
        else
        {
            search = search.Trim();
            entries = await db.SearchEntries(board, search, offset, limit);
            total = await db.ScoresFor(board, search).CountAsync();
        }

        LeaderboardEntry? playerEntry = null;
        if (playerId is not null)
            playerEntry = await db.FindEntry(board, playerId.Value);

        LeaderboardResponse response = new(entries, total, playerEntry);
        return Results.Ok(response);
    }

    private static async Task<IResult> GetScoresAroundPlayer(string gameSlug, string boardSlug, int playerId, LeaderboardDbContext db, int range = 2)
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

        range = Math.Clamp(range, 0, 50);
        int rank = await db.GetRank(board, score);
        int firstRank = Math.Max(1, rank - range);
        int lastRank = rank + range;

        List<LeaderboardEntry> response = await db.GetEntries(board, firstRank - 1, lastRank - firstRank + 1);
        return Results.Ok(response);
    }
}
