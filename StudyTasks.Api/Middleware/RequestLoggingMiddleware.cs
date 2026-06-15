namespace StudyTasks.Api.Middleware;

// Логирование входящего запроса и исходящего ответа.
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;
        var requestId = context.TraceIdentifier;

        _logger.LogInformation(
            "Handling HTTP {Method} {Path}. RequestId={RequestId}",
            request.Method,
            request.Path,
            requestId);

        await _next(context);

        var statusCode = context.Response.StatusCode;

        _logger.LogInformation(
            "Handled HTTP {Method} {Path} with status {StatusCode}. RequestId={RequestId}",
            request.Method,
            request.Path,
            statusCode,
            requestId);
    }
}

