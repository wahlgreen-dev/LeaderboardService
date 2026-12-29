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

        admin.MapPost("/games", CreateGame);
        admin.MapPost("/games/{gameSlug}/boards", CreateBoards);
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
}
