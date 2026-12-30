using System.Net;

namespace LeaderboardService.Tests;

public class SubmitTests : ApiTests
{
    [TestCase("kills", 50, 49)]
    [TestCase("time", 50, 51)]
    public async Task SubmitScore_WorseScore_KeepsBest(string board, long best, long worse)
    {
        TestGame game = await Api.CreateGame("game");
        await game.Submit(board, "player", best, "1.0");
        Submitted submitted = await game.Submit(board, "player", worse, "2.0");

        Assert.That(submitted.IsNewBest, Is.False);
        Assert.That(submitted.BestValue, Is.EqualTo(best));
        Entry entry = (await game.GetTop(board)).Entries.Single();
        Assert.That(entry.Value, Is.EqualTo(best));
        Assert.That(entry.GameVersion, Is.EqualTo("1.0"));
    }

    [TestCase("kills", 50, 51)]
    [TestCase("time", 50, 49)]
    public async Task SubmitScore_BetterScore_ReplacesBest(string board, long old, long better)
    {
        TestGame game = await Api.CreateGame("game");
        await game.Submit(board, "player", old, "1.0");
        Submitted submitted = await game.Submit(board, "player", better, "2.0");

        Assert.That(submitted.IsNewBest, Is.True);
        Assert.That(submitted.BestValue, Is.EqualTo(better));
        Entry entry = (await game.GetTop(board)).Entries.Single();
        Assert.That(entry.Value, Is.EqualTo(better));
        Assert.That(entry.GameVersion, Is.EqualTo("2.0"));
    }

    [Test]
    public async Task SubmitScore_ManyAtOnce_KeepsBest()
    {
        TestGame game = await Api.CreateGame("game");
        IEnumerable<Task<Submitted>> submits = Enumerable.Range(1, 30).Select(value => game.Submit("kills", "player", value));
        await Task.WhenAll(submits);

        Entry entry = (await game.GetTop("kills")).Entries.Single();
        Assert.That(entry.Value, Is.EqualTo(30));
    }

    [Test]
    public async Task SubmitScore_TooMany_BlocksOnlyThatAddress()
    {
        TestGame game = await Api.CreateGame("game");
        string spammer = TestGame.CreateAddress();
        HttpStatusCode status = HttpStatusCode.OK;
        for (int attempt = 0; attempt < 500 && status == HttpStatusCode.OK; attempt++)
            status = (await game.TrySubmit("kills", "spammer", attempt, game.ApiKey, spammer)).StatusCode;

        Assert.That(status, Is.EqualTo(HttpStatusCode.TooManyRequests));
        await game.Submit("kills", "someone else", 1);
        Assert.That(await game.GetNames("kills"), Does.Contain("someone else"));
    }

    [Test]
    public async Task AddPlays_ManyAtOnce_CountsAll()
    {
        TestGame game = await Api.CreateGame("game");
        await Task.WhenAll(Enumerable.Range(1, 20).Select(number => game.TryAddPlays(game.ApiKey, 2)));

        GameInfo info = await Api.Get<GameInfo>("/game");
        Assert.That(info.PlayCount, Is.EqualTo(40));
    }

    [Test]
    public async Task AddPlays_NegativeAmount_DoesNotLowerCount()
    {
        TestGame game = await Api.CreateGame("game");
        await game.TryAddPlays(game.ApiKey, 5);
        await game.TryAddPlays(game.ApiKey, -3);

        GameInfo info = await Api.Get<GameInfo>("/game");
        Assert.That(info.PlayCount, Is.EqualTo(5));
    }
}
