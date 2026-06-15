using System.Diagnostics;

namespace StudyTasks.Api.Middleware;

// Измеряет время обработки запроса и пишет его в лог.
public class PerformanceMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PerformanceMiddleware> _logger;

    public PerformanceMiddleware(
        RequestDelegate next,
        ILogger<PerformanceMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        await _next(context);

        stopwatch.Stop();

        var elapsedMs = stopwatch.ElapsedMilliseconds;
        var requestId = context.TraceIdentifier;

        _logger.LogInformation(
            "Request {Method} {Path} completed in {ElapsedMilliseconds} ms. RequestId={RequestId}",
            context.Request.Method,
            context.Request.Path,
            elapsedMs,
            requestId);
    }
}

