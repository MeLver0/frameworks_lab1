namespace StudyTasks.Api.Exceptions;

public class NotFoundException : ApiException
{
    public NotFoundException(string message, string errorCode = "item_not_found")
        : base(message, StatusCodes.Status404NotFound, errorCode)
    {
    }
}

