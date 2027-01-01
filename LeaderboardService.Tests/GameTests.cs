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

    [Test]
    public async Task HideGame_RemovedFromList_StillWorks()
    {
        TestGame game = await Api.CreateGame("game");
        await Api.CreateGame("other");
        await game.Submit("kills", "player", 10);
        await Api.SendAsAdmin(HttpMethod.Put, "/admin/games/game/hidden", new { hidden = true });
        await game.Submit("kills", "player", 20);

        Assert.That(await GetGameSlugs(), Is.EqualTo(new[] { "other" }));
        Assert.That(await game.GetNames("kills"), Is.EqualTo(new[] { "player" }));

        await Api.SendAsAdmin(HttpMethod.Put, "/admin/games/game/hidden", new { hidden = false });
        Assert.That(await GetGameSlugs(), Is.EqualTo(new[] { "game", "other" }));
    }

    [Test]
    public async Task HideBoard_RemovedFromGame_StillWorks()
    {
        TestGame game = await Api.CreateGame("game");
        TestGame other = await Api.CreateGame("other");
        await Api.SendAsAdmin(HttpMethod.Put, "/admin/games/game/boards/kills/hidden", new { hidden = true });
        await game.Submit("kills", "player", 10);

        Assert.That(await GetBoardSlugs(game), Is.EqualTo(new[] { "time" }));
        Assert.That(await GetBoardSlugs(other), Is.EqualTo(new[] { "kills", "time" }));
        Assert.That(await game.GetNames("kills"), Is.EqualTo(new[] { "player" }));
    }

    private async Task<List<string>> GetGameSlugs()
    {
        List<GameListed> games = await Api.Get<List<GameListed>>("/");
        return games.Select(game => game.Slug).ToList();
    }

    private async Task<List<string>> GetBoardSlugs(TestGame game)
    {
        GameInfo info = await Api.Get<GameInfo>($"/{game.Slug}");
        return info.Boards.Select(board => board.Slug).ToList();
    }
}
