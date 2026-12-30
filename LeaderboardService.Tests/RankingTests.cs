namespace LeaderboardService.Tests;

public class RankingTests : ApiTests
{
    [Test]
    public async Task GetTopScores_DescendingBoard_HighestFirst()
    {
        TestGame game = await Api.CreateGame("game");
        await game.Submit("kills", "low", 5);
        await game.Submit("kills", "high", 100);
        await game.Submit("kills", "middle", 20);

        Assert.That(await game.GetNames("kills"), Is.EqualTo(new[] { "high", "middle", "low" }));
    }

    [Test]
    public async Task GetTopScores_AscendingBoard_LowestFirst()
    {
        TestGame game = await Api.CreateGame("game");
        await game.Submit("time", "slow", 100_000);
        await game.Submit("time", "fast", 5_000);
        await game.Submit("time", "middle", 20_000);

        Assert.That(await game.GetNames("time"), Is.EqualTo(new[] { "fast", "middle", "slow" }));
    }

    [TestCase("kills")]
    [TestCase("time")]
    public async Task GetTopScores_TiedScores_EarliestFirst(string board)
    {
        TestGame game = await Api.CreateGame("game");
        await game.Submit(board, "first", 10);
        await game.Submit(board, "second", 10);
        await game.Submit(board, "first", 10);

        Assert.That(await game.GetNames(board), Is.EqualTo(new[] { "first", "second" }));
    }

    [TestCase("kills")]
    [TestCase("time")]
    public async Task Rank_TiedScores_SameInAllEndpoints(string board)
    {
        TestGame game = await Api.CreateGame("game");
        long[] values = [30, 10, 30, 20, 10, 30, 40, 20];
        for (int number = 0; number < values.Length; number++)
            await game.Submit(board, $"player{number}", values[number]);

        Board top = await game.GetTop(board);
        Assert.That(top.Entries, Has.Count.EqualTo(values.Length));
        Assert.That(top.Entries.Select(entry => entry.Rank), Is.EqualTo(Enumerable.Range(1, values.Length)));

        foreach (Entry entry in top.Entries)
        {
            Board withPlayer = await game.GetTop(board, 1, entry.PlayerId);
            List<Entry> around = await game.GetAround(board, entry.PlayerId, 0);
            Submitted submitted = await game.Submit(board, entry.DisplayName, entry.Value);

            Assert.That(withPlayer.Player, Is.EqualTo(entry));
            Assert.That(around, Is.EqualTo(new[] { entry }));
            Assert.That(submitted.Rank, Is.EqualTo(entry.Rank));
        }
    }

    [TestCase(1, new[] { 1, 2, 3 })]
    [TestCase(2, new[] { 1, 2, 3, 4 })]
    [TestCase(3, new[] { 1, 2, 3, 4, 5 })]
    [TestCase(5, new[] { 3, 4, 5 })]
    public async Task GetScoresAroundPlayer_NearEdge_ReturnsExistingNeighbours(int rank, int[] expectedRanks)
    {
        TestGame game = await Api.CreateGame("game");
        for (int value = 1; value <= 5; value++)
            await game.Submit("time", $"player{value}", value);

        Board top = await game.GetTop("time");
        Entry player = top.Entries.Single(entry => entry.Rank == rank);
        List<Entry> around = await game.GetAround("time", player.PlayerId, 2);

        Assert.That(around.Select(entry => entry.Rank), Is.EqualTo(expectedRanks));
        Assert.That(around, Does.Contain(player));
    }
}
