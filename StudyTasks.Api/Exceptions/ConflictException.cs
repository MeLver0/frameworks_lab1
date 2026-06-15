namespace StudyTasks.Api.Exceptions;

public class ConflictException : ApiException
{
    public ConflictException(string message, string errorCode = "conflict_error")
        : base(message, StatusCodes.Status409Conflict, errorCode)
    {
    }
}

