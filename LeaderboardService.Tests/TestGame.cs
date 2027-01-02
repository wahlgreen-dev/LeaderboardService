using System.Collections.Concurrent;
using System.Net.Http.Json;

namespace LeaderboardService.Tests;

public class TestGame(TestApi api, string slug, string apiKey)
{
    private static int addressCount;
    private readonly ConcurrentDictionary<string, Guid> credentials = new();

    public string Slug { get; } = slug;
    public string ApiKey { get; } = apiKey;

    public string GetCredential(string player)
    {
        return credentials.GetOrAdd(player, name => Guid.NewGuid()).ToString();
    }

    public async Task<Submitted> Submit(string board, string player, long value, string? gameVersion = null)
    {
        HttpResponseMessage response = await TrySubmit(board, player, value, ApiKey, CreateAddress(), gameVersion);
        response.EnsureSuccessStatusCode();
        Submitted? submitted = await response.Content.ReadFromJsonAsync<Submitted>();
        return submitted!;
    }

    public async Task<HttpResponseMessage> TrySubmit(string board, string player, long value, string key, string address, string? gameVersion = null)
    {
        object body = new { provider = "guest", credential = GetCredential(player), displayName = player, value, gameVersion };
        return await Post($"/{Slug}/{board}", key, address, body);
    }

    public async Task<HttpResponseMessage> TryAddPlays(string key, int amount)
    {
        return await Post($"/{Slug}/plays", key, CreateAddress(), new { amount });
    }

    public async Task<Board> GetTop(string board, int limit = 100, int? playerId = null)
    {
        string path = $"/{Slug}/{board}?limit={limit}";
        if (playerId is not null)
            path += $"&playerId={playerId}";

        return await api.Get<Board>(path);
    }

    public async Task<Board> GetPage(string board, int limit, int offset)
    {
        return await api.Get<Board>($"/{Slug}/{board}?limit={limit}&offset={offset}");
    }

    public async Task<Board> Search(string board, string name)
    {
        return await api.Get<Board>($"/{Slug}/{board}?search={Uri.EscapeDataString(name)}");
    }

    public async Task<List<Entry>> GetAround(string board, int playerId, int range)
    {
        return await api.Get<List<Entry>>($"/{Slug}/{board}/around/{playerId}?range={range}");
    }

    public async Task<List<string>> GetNames(string board)
    {
        Board top = await GetTop(board);
        return top.Entries.Select(entry => entry.DisplayName).ToList();
    }

    public static string CreateAddress()
    {
        int number = Interlocked.Increment(ref addressCount);
        return $"10.{number / 65536 % 256}.{number / 256 % 256}.{number % 256}";
    }

    private async Task<HttpResponseMessage> Post(string path, string key, string address, object body)
    {
        HttpRequestMessage request = new(HttpMethod.Post, path);
        request.Headers.Add("Api-Key", key);
        request.Headers.Add("X-Forwarded-For", address);
        request.Content = JsonContent.Create(body);
        return await api.Send(request);
    }
}
