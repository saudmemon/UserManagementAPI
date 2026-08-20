using System.Text.Json;

namespace UserManagementAPI.Middleware;

public class TokenAuthenticationMiddleware
{
    private const string ValidToken = "dev-token";
    private readonly RequestDelegate next;
    private readonly ILogger<TokenAuthenticationMiddleware> logger;

    public TokenAuthenticationMiddleware(RequestDelegate next, ILogger<TokenAuthenticationMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        string? authorizationHeader = context.Request.Headers.Authorization.FirstOrDefault();
        string expectedHeader = $"Bearer {ValidToken}";

        if (!string.Equals(authorizationHeader, expectedHeader, StringComparison.Ordinal))
        {
            logger.LogWarning("Unauthorized request: {Method} {Path}", context.Request.Method, context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                error = "Unauthorized. Provide a valid bearer token."
            }));

            return;
        }

        await next(context);
    }
}
