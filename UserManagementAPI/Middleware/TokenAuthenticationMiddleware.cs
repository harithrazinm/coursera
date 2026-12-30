using System.Security.Cryptography;
using System.Text;

namespace UserManagementAPI.Middleware;

/// <summary>Requires "Authorization: Bearer &lt;token&gt;" on every request.</summary>
public class TokenAuthenticationMiddleware(
    RequestDelegate next, IConfiguration configuration, ILogger<TokenAuthenticationMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var expected = configuration["ApiToken"];
        var header = context.Request.Headers.Authorization.ToString();

        if (string.IsNullOrEmpty(expected) || !Matches(header, $"Bearer {expected}"))
        {
            logger.LogWarning("Unauthorized {Method} {Path}", context.Request.Method, context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized." });
            return;
        }

        await next(context);
    }

    private static bool Matches(string actual, string expected) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(actual), Encoding.UTF8.GetBytes(expected));
}
