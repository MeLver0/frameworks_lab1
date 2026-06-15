namespace StudyTasks.Api.Dtos;

public class CreateItemRequest
{
    public string Title { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public int Difficulty { get; set; }

    public int EstimatedMinutes { get; set; }

    public bool IsCompleted { get; set; }
}

