using System.Text.Json;
using System.Text.Json.Serialization;
using LeaderboardService.Data;
using LeaderboardService.Endpoints;
using Microsoft.EntityFrameworkCore;

namespace LeaderboardService;

public class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        builder.Services.AddDbContext<LeaderboardDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("Leaderboard")));
        builder.Services.AddValidation();
        builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false)));

        WebApplication app = builder.Build();

        app.MapGet("/", () => "Hello World!");
        app.MapAdminEndpoints();
        app.MapScoreEndpoints();

        app.Run();
    }
}
