using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Routing;

namespace LeaderboardService.Tests;

public class AccessTests : ApiTests
{
    [Test]
    public async Task ApiKey_FromOtherGame_IsRefused()
    {
        TestGame game = await Api.CreateGame("game");
        TestGame other = await Api.CreateGame("other");
        HttpResponseMessage submit = await game.TrySubmit("kills", "player", 10, other.ApiKey, TestGame.CreateAddress());
        HttpResponseMessage plays = await game.TryAddPlays(other.ApiKey, 1);

        Assert.That(submit.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(plays.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(await game.GetNames("kills"), Is.Empty);
        Assert.That((await Api.Get<GameInfo>("/game")).PlayCount, Is.EqualTo(0));
    }

    [Test]
    public async Task ReplaceApiKey_OldKey_StopsWorking()
    {
        TestGame game = await Api.CreateGame("game");
        HttpResponseMessage response = await Api.SendAsAdmin(HttpMethod.Post, "/admin/games/game/key");
        KeyReplaced? replaced = await response.Content.ReadFromJsonAsync<KeyReplaced>();

        HttpResponseMessage withOldKey = await game.TrySubmit("kills", "player", 10, game.ApiKey, TestGame.CreateAddress());
        HttpResponseMessage withNewKey = await game.TrySubmit("kills", "player", 10, replaced!.ApiKey, TestGame.CreateAddress());

        Assert.That(withOldKey.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(withNewKey.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task DeletePlayer_InTwoGames_OnlyAffectsOneGame()
    {
        TestGame game = await Api.CreateGame("game");
        TestGame other = await Api.CreateGame("other");
        Submitted cheater = await game.Submit("kills", "cheater", 999);
        await game.Submit("time", "cheater", 1);
        await game.Submit("kills", "honest", 10);
        await other.Submit("kills", "cheater", 999);

        HttpResponseMessage wrongGame = await Api.SendAsAdmin(HttpMethod.Delete, $"/admin/games/other/players/{cheater.PlayerId}");
        HttpResponseMessage rightGame = await Api.SendAsAdmin(HttpMethod.Delete, $"/admin/games/game/players/{cheater.PlayerId}");

        Assert.That(wrongGame.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        Assert.That(rightGame.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(await game.GetNames("kills"), Is.EqualTo(new[] { "honest" }));
        Assert.That(await game.GetNames("time"), Is.Empty);
        Assert.That(await other.GetNames("kills"), Is.EqualTo(new[] { "cheater" }));
    }

    [Test]
    public async Task DeleteScore_OnlyAffectsOneBoard()
    {
        TestGame game = await Api.CreateGame("game");
        Submitted player = await game.Submit("kills", "player", 10);
        await game.Submit("time", "player", 10);
        await Api.SendAsAdmin(HttpMethod.Delete, $"/admin/games/game/boards/kills/scores/{player.PlayerId}");

        Assert.That(await game.GetNames("kills"), Is.Empty);
        Assert.That(await game.GetNames("time"), Is.EqualTo(new[] { "player" }));
    }

    [Test]
    public async Task Responses_NeverContainCredential()
    {
        TestGame game = await Api.CreateGame("game");
        HttpResponseMessage submit = await game.TrySubmit("kills", "player", 10, game.ApiKey, TestGame.CreateAddress());
        Entry player = (await game.GetTop("kills")).Entries.Single();
        HttpResponseMessage rename = await Api.SendAsAdmin(HttpMethod.Patch, $"/admin/games/game/players/{player.PlayerId}", new { displayName = "renamed" });

        string[] responses =
        [
            await submit.Content.ReadAsStringAsync(),
            await rename.Content.ReadAsStringAsync(),
            await Api.GetText("/game"),
            await Api.GetText($"/game/kills?playerId={player.PlayerId}"),
            await Api.GetText($"/game/kills/around/{player.PlayerId}")
        ];

        Assert.That(responses, Has.All.Not.Contains(game.GetCredential("player")).IgnoreCase);
    }

    [Test]
    public async Task AdminEndpoints_RefuseWrongKey()
    {
        await Api.CreateGame("game");
        List<RouteEndpoint> endpoints = Api.GetEndpoints().Where(endpoint => endpoint.RoutePattern.RawText!.StartsWith("/admin")).ToList();
        Assert.That(endpoints, Is.Not.Empty);

        foreach (RouteEndpoint endpoint in endpoints)
        {
            string method = endpoint.Metadata.GetRequiredMetadata<HttpMethodMetadata>().HttpMethods.Single();
            string path = endpoint.RoutePattern.RawText!.Replace("{gameSlug}", "game").Replace("{boardSlug}", "kills").Replace("{playerId}", "1");
            object body = new { slug = "new", name = "New", displayName = "New", count = 1, hidden = true, boards = new[] { new { slug = "new", name = "New", sortOrder = "ascending" } } };
            HttpResponseMessage response = await Api.SendAsAdmin(new HttpMethod(method), path, method is "GET" or "DELETE" ? null : body, "wrong");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized), $"{method} {path} ");
        }
    }
}
