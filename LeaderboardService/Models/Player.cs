using LeaderboardService.DTOs;

namespace LeaderboardService.Models;

public class Player
{
    public int Id { get; set; }

    public int GameId { get; set; }
    public Game Game { get; set; } = null!;

    public PlayerProvider Provider { get; set; }
    public string ExternalId { get; set; } = null!;
    public string DisplayName { get; set; } = null!;

    private Player() { }

    public Player(SubmitScoreRequest request, string externalId, int gameId)
    {
        GameId = gameId;
        Provider = request.Provider;
        ExternalId = externalId;
        DisplayName = request.DisplayName;
    }
}
