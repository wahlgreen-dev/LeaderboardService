using System.Text.Json;
using System.Text.Json.Serialization;
using LeaderboardService.Data;
using LeaderboardService.Endpoints;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

namespace LeaderboardService;

public class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        builder.Services.AddDbContext<LeaderboardDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("Leaderboard")));
        builder.Services.AddValidation();
        builder.Services.AddRateLimiter(RateLimits.Configure);
        builder.Services.Configure<ForwardedHeadersOptions>(RateLimits.ConfigureForwardedHeaders);
        builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
        builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false)));

        WebApplication app = builder.Build();

        using (IServiceScope scope = app.Services.CreateScope())
            scope.ServiceProvider.GetRequiredService<LeaderboardDbContext>().Database.Migrate();

        app.UseForwardedHeaders();
        app.UseCors();
        app.UseRateLimiter();
        app.MapAdminEndpoints();
        app.MapScoreEndpoints();

        app.Run();
    }
}
