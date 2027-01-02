namespace LeaderboardService.Tests;

public class SearchTests : ApiTests
{
    [TestCase("kills")]
    [TestCase("time")]
    public async Task GetTopScores_PageByPage_SameAsWholeBoard(string board)
    {
        TestGame game = await Api.CreateGame("game");
        long[] values = [30, 10, 30, 20, 10, 40, 20];
        for (int number = 0; number < values.Length; number++)
            await game.Submit(board, $"player{number}", values[number]);

        Board whole = await game.GetTop(board);
        List<Entry> pages = [];
        for (int offset = 0; offset < values.Length; offset += 3)
        {
            Board page = await game.GetPage(board, 3, offset);
            Assert.That(page.Total, Is.EqualTo(values.Length));
            pages.AddRange(page.Entries);
        }

        Assert.That(pages, Is.EqualTo(whole.Entries));
    }

    [Test]
    public async Task GetTopScores_OffsetPastEnd_IsEmpty()
    {
        TestGame game = await Api.CreateGame("game");
        await game.Submit("kills", "player", 10);
        Board page = await game.GetPage("kills", 10, 5);

        Assert.That(page.Entries, Is.Empty);
        Assert.That(page.Total, Is.EqualTo(1));
    }

    [TestCase("kills", new[] { 2, 4 })]
    [TestCase("time", new[] { 1, 3 })]
    public async Task Search_PartOfName_KeepsRank(string board, int[] expectedRanks)
    {
        TestGame game = await Api.CreateGame("game");
        TestGame other = await Api.CreateGame("other");
        await game.Submit(board, "Hanna", 1);
        await game.Submit(board, "Bob", 2);
        await game.Submit(board, "ANNE", 3);
        await game.Submit(board, "Carl", 4);
        await other.Submit(board, "Anna", 5);
        Board result = await game.Search(board, " ann ");

        Assert.That(result.Entries.Select(entry => entry.DisplayName), Is.EquivalentTo(new[] { "Hanna", "ANNE" }));
        Assert.That(result.Entries.Select(entry => entry.Rank), Is.EqualTo(expectedRanks));
        Assert.That(result.Total, Is.EqualTo(2));
    }

    [TestCase("%", "100%")]
    [TestCase("_", "under_score")]
    [TestCase("\\", "back\\slash")]
    public async Task Search_SpecialCharacter_IsOrdinaryText(string search, string expectedName)
    {
        TestGame game = await Api.CreateGame("game");
        foreach (string name in new[] { "100%", "under_score", "back\\slash", "plain" })
            await game.Submit("kills", name, 10);

        Board result = await game.Search("kills", search);
        Assert.That(result.Entries.Select(entry => entry.DisplayName), Is.EqualTo(new[] { expectedName }));
    }
}
