namespace LeaderboardService.Tests;

public record GameCreated(string ApiKey);

public record KeyReplaced(string ApiKey);

public record GameInfo(long PlayCount, List<BoardListed> Boards);

public record BoardListed(string Slug);

public record GameListed(string Slug, string Name);

public record Submitted(int PlayerId, long BestValue, bool IsNewBest, int Rank);

public record Entry(int Rank, int PlayerId, string DisplayName, long Value, string? GameVersion);

public record Board(List<Entry> Entries, int Total, Entry? Player);
