using StudyTasks.Api.Dtos;

namespace StudyTasks.Api.Services;

public interface IItemService
{
    Task<IReadOnlyCollection<ItemResponse>> GetAllAsync(
        string? subject = null,
        bool? isCompleted = null,
        string? sortBy = null);

    Task<ItemResponse> GetByIdAsync(int id);

    Task<ItemResponse> CreateAsync(CreateItemRequest request);
}

