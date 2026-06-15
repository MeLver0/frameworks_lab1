using System.Net;
using System.Text.Json;
using StudyTasks.Api.Dtos;
using StudyTasks.Api.Exceptions;

namespace StudyTasks.Api.Middleware;

// Глобальная обработка исключений и преобразование в единый JSON-формат ошибок.
public class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ApiException apiEx)
        {
            await HandleApiExceptionAsync(context, apiEx);
        }
        catch (Exception ex)
        {
            await HandleUnhandledExceptionAsync(context, ex);
        }
    }

    private async Task HandleApiExceptionAsync(HttpContext context, ApiException exception)
    {
        var requestId = context.TraceIdentifier;

        _logger.LogWarning(
            exception,
            "Handled API exception {ErrorCode} with status {StatusCode}. RequestId={RequestId}",
            exception.ErrorCode,
            exception.StatusCode,
            requestId);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = exception.StatusCode;

        var error = new ErrorResponse
        {
            ErrorCode = exception.ErrorCode,
            Message = exception.Message,
            RequestId = requestId
        };

        var json = JsonSerializer.Serialize(error, SerializerOptions);
        await context.Response.WriteAsync(json);
    }

    private async Task HandleUnhandledExceptionAsync(HttpContext context, Exception exception)
    {
        var requestId = context.TraceIdentifier;

        _logger.LogError(
            exception,
            "Unhandled exception occurred. RequestId={RequestId}",
            requestId);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var error = new ErrorResponse
        {
            ErrorCode = "internal_error",
            Message = "An unexpected error has occurred.",
            RequestId = requestId
        };

        var json = JsonSerializer.Serialize(error, SerializerOptions);
        await context.Response.WriteAsync(json);
    }
}

