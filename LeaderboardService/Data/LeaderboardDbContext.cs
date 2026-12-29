using LeaderboardService.Models;
using Microsoft.EntityFrameworkCore;

namespace LeaderboardService.Data;

public class LeaderboardDbContext(DbContextOptions<LeaderboardDbContext> options) : DbContext(options)
{
    public DbSet<Game> Games { get; set; }
    public DbSet<Leaderboard> Leaderboards { get; set; }
    public DbSet<Player> Players { get; set; }
    public DbSet<Score> Scores { get; set; }

    public async Task<Game?> FindGame(string slug)
    {
        return await Games.SingleOrDefaultAsync(game => game.Slug == slug);
    } 

    public async Task<Leaderboard?> FindBoard(Game game, string slug)
    {
        return await BoardsFor(game).SingleOrDefaultAsync(board => board.Slug == slug);
    }

    public IQueryable<Leaderboard> BoardsFor(Game game)
    {
        return Leaderboards.Where(board => board.GameId == game.Id);
    }

    public async Task<Player?> FindPlayer(Game game, PlayerProvider provider, string externalId)
    {
        return await Players
            .Where(player => player.GameId == game.Id)
            .Where(player => player.Provider == provider)
            .Where(player => player.ExternalId == externalId)
            .SingleOrDefaultAsync();
    }

    public async Task<Score?> FindScore(Leaderboard board, Player player)
    {
        return await Scores
            .Where(score => score.LeaderboardId == board.Id)
            .Where(score => score.PlayerId == player.Id)
            .SingleOrDefaultAsync();
    }

    public async Task<int> GetRank(Leaderboard board, Score score)
    {
        IQueryable<Score> boardScores = Scores.Where(other => other.LeaderboardId == board.Id);

        int betterScores;
        if (board.SortOrder == SortOrder.Ascending)
            betterScores = await boardScores.CountAsync(other => other.Value < score.Value);
        else
            betterScores = await boardScores.CountAsync(other => other.Value > score.Value);

        int earlierTies = await boardScores
            .Where(other => other.Value == score.Value)
            .Where(other => other.AchievedAt < score.AchievedAt)
            .CountAsync();

        return betterScores + earlierTies + 1;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>()
            .HasIndex(game => game.Slug)
            .IsUnique();

        modelBuilder.Entity<Leaderboard>()
            .HasIndex(board => new { board.GameId, board.Slug })
            .IsUnique();

        modelBuilder.Entity<Player>()
            .HasIndex(player => new { player.GameId, player.Provider, player.ExternalId })
            .IsUnique();

        modelBuilder.Entity<Player>()
            .Property(player => player.Provider)
            .HasConversion<string>();

        modelBuilder.Entity<Score>()
            .HasIndex(score => new { score.LeaderboardId, score.PlayerId })
            .IsUnique();

        modelBuilder.Entity<Score>()
            .HasIndex(score => new { score.LeaderboardId, score.Value, score.AchievedAt });

        modelBuilder.Entity<Score>()
            .Property(score => score.AchievedAt)
            .HasConversion(value => value, value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
    }
}
