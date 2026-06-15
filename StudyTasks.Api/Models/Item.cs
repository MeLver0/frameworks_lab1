namespace StudyTasks.Api.Models;

public class Item
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public int Difficulty { get; set; }

    public int EstimatedMinutes { get; set; }

    public bool IsCompleted { get; set; }
}

