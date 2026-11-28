using System.Diagnostics;

namespace Helpdesk;

public sealed class RequestLogMiddleware(RequestDelegate next, ILogger<RequestLogMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var start = Stopwatch.GetTimestamp();
        var endpoint = context.GetEndpoint()?.DisplayName;
        context.Response.Headers["X-Trace-Id"] = context.TraceIdentifier;
        await next(context);
        logger.LogInformation("{TraceId} {Method} {Path} → {Status} ({ElapsedMs:F1} ms), {Endpoint}",
            context.TraceIdentifier, context.Request.Method, context.Request.Path,
            context.Response.StatusCode, Stopwatch.GetElapsedTime(start).TotalMilliseconds, endpoint);
    }
}
