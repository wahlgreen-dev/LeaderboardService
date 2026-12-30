using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;

namespace LeaderboardService;

public static class RateLimits
{
    public const string Submit = "submit";

    private const int SubmitsPerMinute = 20;

    public static void Configure(RateLimiterOptions options)
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.AddPolicy(Submit, LimitByAddress);
    }

    public static void ConfigureForwardedHeaders(ForwardedHeadersOptions options)
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor;
        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
    }

    private static RateLimitPartition<string> LimitByAddress(HttpContext context)
    {
        string address = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(address, key => CreateSubmitOptions());
    }

    private static FixedWindowRateLimiterOptions CreateSubmitOptions()
    {
        return new FixedWindowRateLimiterOptions
        {
            PermitLimit = SubmitsPerMinute,
            Window = TimeSpan.FromMinutes(1)
        };
    }
}
