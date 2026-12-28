namespace LeaderboardService.Auth;

public class AdminKeyFilter(IConfiguration configuration) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        string? adminKey = configuration["AdminKey"];
        string? providedKey = context.HttpContext.Request.Headers["Admin-Key"];

        if (string.IsNullOrEmpty(adminKey) || string.IsNullOrEmpty(providedKey))
            return Results.Unauthorized();

        if (!ApiKeys.Matches(providedKey, ApiKeys.Hash(adminKey)))
            return Results.Unauthorized();

        return await next(context);
    }
}
