namespace LeaderboardService.Tests;

public class GameTests : ApiTests
{
    [Test]
    public async Task GetGames_SeveralGames_SortedByName()
    {
        await Api.CreateGame("second");
        await Api.CreateGame("first");
        List<GameListed> games = await Api.Get<List<GameListed>>("/");

        Assert.That(games, Is.EqualTo(new[] { new GameListed("first", "first"), new GameListed("second", "second") }));
    }
}
