namespace StudyTasks.Api.Exceptions;

public class ValidationException : ApiException
{
    public ValidationException(string message, string errorCode = "validation_error")
        : base(message, StatusCodes.Status400BadRequest, errorCode)
    {
    }
}

