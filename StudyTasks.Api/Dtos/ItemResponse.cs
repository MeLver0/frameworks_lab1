using StudyTasks.Api.Models;

namespace StudyTasks.Api.Dtos;

public class ItemResponse
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public int Difficulty { get; set; }

    public int EstimatedMinutes { get; set; }

    public bool IsCompleted { get; set; }

    public static ItemResponse FromDomain(Item item) =>
        new()
        {
            Id = item.Id,
            Title = item.Title,
            Subject = item.Subject,
            Difficulty = item.Difficulty,
            EstimatedMinutes = item.EstimatedMinutes,
            IsCompleted = item.IsCompleted
        };
}

