namespace UserManagementAPI.Middleware;

/// <summary>Logs the method, path and response status of each request.</summary>
public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        await next(context);

        logger.LogInformation("{Method} {Path} responded {StatusCode}",
            context.Request.Method, context.Request.Path, context.Response.StatusCode);
    }
}
