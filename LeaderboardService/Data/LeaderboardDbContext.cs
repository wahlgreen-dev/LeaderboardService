using LeaderboardService.Models;
using Microsoft.EntityFrameworkCore;

namespace LeaderboardService.Data;

public class LeaderboardDbContext(DbContextOptions<LeaderboardDbContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Leaderboard> Leaderboards => Set<Leaderboard>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Score> Scores => Set<Score>();

    public Task<Game?> FindGame(string slug) => Games.SingleOrDefaultAsync(game => game.Slug == slug);

    public IQueryable<Leaderboard> BoardsFor(Game game) => Leaderboards.Where(board => board.GameId == game.Id);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>()
            .HasIndex(game => game.Slug)
            .IsUnique();

        modelBuilder.Entity<Leaderboard>()
            .HasIndex(leaderboard => new { leaderboard.GameId, leaderboard.Slug })
            .IsUnique();

        modelBuilder.Entity<Player>(entity =>
        {
            entity.Property(player => player.Provider).HasConversion<string>();
            entity.HasIndex(player => new { player.GameId, player.Provider, player.ExternalId }).IsUnique();
        });

        modelBuilder.Entity<Score>(entity =>
        {
            entity.HasIndex(score => new { score.LeaderboardId, score.PlayerId }).IsUnique();
            entity.HasIndex(score => new { score.LeaderboardId, score.Value, score.AchievedAt });
            entity.Property(score => score.AchievedAt).HasConversion(value => value, value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
        });
    }
}
