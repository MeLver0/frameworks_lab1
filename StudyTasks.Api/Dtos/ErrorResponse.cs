namespace StudyTasks.Api.Dtos;

public class ErrorResponse
{
    public string ErrorCode { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string RequestId { get; init; } = string.Empty;
}

