using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace LeaderboardService.Tests;

public sealed class TestApi : IDisposable
{
    public const string AdminKey = "test-admin-key";

    private readonly string databasePath = Path.Combine(Path.GetTempPath(), $"leaderboard-test-{Guid.NewGuid()}.db");
    private readonly WebApplicationFactory<Program> factory;
    private readonly HttpClient client;

    public TestApi()
    {
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(Configure);
        client = factory.CreateClient();
    }

    public async Task<TestGame> CreateGame(string slug)
    {
        HttpResponseMessage response = await SendAsAdmin(HttpMethod.Post, "/admin/games", new { slug, name = slug });
        response.EnsureSuccessStatusCode();
        GameCreated? game = await response.Content.ReadFromJsonAsync<GameCreated>();

        object[] boards =
        [
            new { slug = "kills", name = "Kills", sortOrder = "descending" },
            new { slug = "time", name = "Time", sortOrder = "ascending", format = "timeMs" }
        ];
        HttpResponseMessage boardsResponse = await SendAsAdmin(HttpMethod.Post, $"/admin/games/{slug}/boards", new { boards });
        boardsResponse.EnsureSuccessStatusCode();

        return new TestGame(this, slug, game!.ApiKey);
    }

    public async Task<HttpResponseMessage> SendAsAdmin(HttpMethod method, string path, object? body = null, string adminKey = AdminKey)
    {
        HttpRequestMessage request = new(method, path);
        request.Headers.Add("Admin-Key", adminKey);
        if (body is not null)
            request.Content = JsonContent.Create(body);

        return await client.SendAsync(request);
    }

    public async Task<HttpResponseMessage> Send(HttpRequestMessage request)
    {
        return await client.SendAsync(request);
    }

    public async Task<T> Get<T>(string path)
    {
        T? result = await client.GetFromJsonAsync<T>(path);
        return result!;
    }

    public async Task<string> GetText(string path)
    {
        return await client.GetStringAsync(path);
    }

    public List<RouteEndpoint> GetEndpoints()
    {
        EndpointDataSource source = factory.Services.GetRequiredService<EndpointDataSource>();
        return source.Endpoints.OfType<RouteEndpoint>().ToList();
    }

    public void Dispose()
    {
        client.Dispose();
        factory.Dispose();
        foreach (string suffix in new[] { "", "-wal", "-shm" })
            File.Delete(databasePath + suffix);
    }

    private void Configure(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Leaderboard", $"Data Source={databasePath};Pooling=False");
        builder.UseSetting("AdminKey", AdminKey);
        builder.UseSetting("Logging:LogLevel:Default", "Warning");
    }
}
