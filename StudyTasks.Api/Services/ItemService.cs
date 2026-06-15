using StudyTasks.Api.Dtos;
using StudyTasks.Api.Exceptions;
using StudyTasks.Api.Models;
using StudyTasks.Api.Repositories;

namespace StudyTasks.Api.Services;

// Сервис инкапсулирует бизнес-логику: валидация и правила предметной области.
public class ItemService : IItemService
{
    private const int MaxDifficulty = 5;
    private const int MinDifficulty = 1;
    private const int MaxTitleLength = 100;
    private const int MaxSubjectLength = 50;
    private const int MaxEstimatedMinutesPerDay = 480;

    private readonly IItemRepository _repository;

    public ItemService(IItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyCollection<ItemResponse>> GetAllAsync(
        string? subject = null,
        bool? isCompleted = null,
        string? sortBy = null)
    {
        var items = await _repository.GetAllAsync(subject, isCompleted, sortBy);
        return items.Select(ItemResponse.FromDomain).ToList().AsReadOnly();
    }

    public async Task<ItemResponse> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item is null)
        {
            throw new NotFoundException($"Item with id={id} was not found.");
        }

        return ItemResponse.FromDomain(item);
    }

    public async Task<ItemResponse> CreateAsync(CreateItemRequest request)
    {
        ValidateRequest(request);

        // Правило предметной области: нельзя слишком длинное задание на один день
        if (request.EstimatedMinutes > MaxEstimatedMinutesPerDay)
        {
            throw new ValidationException(
                $"EstimatedMinutes cannot be greater than {MaxEstimatedMinutesPerDay} for a single day task.",
                errorCode: "business_rule_violation");
        }

        // Правило предметной области: уникальность Title + Subject
        var duplicateExists = await _repository.ExistsByTitleAndSubjectAsync(
            request.Title.Trim(),
            request.Subject.Trim());

        if (duplicateExists)
        {
            throw new ConflictException(
                $"Item with title '{request.Title}' and subject '{request.Subject}' already exists.",
                errorCode: "item_already_exists");
        }

        var item = new Item
        {
            Title = request.Title.Trim(),
            Subject = request.Subject.Trim(),
            Difficulty = request.Difficulty,
            EstimatedMinutes = request.EstimatedMinutes,
            IsCompleted = request.IsCompleted
        };

        var created = await _repository.CreateAsync(item);
        return ItemResponse.FromDomain(created);
    }

    private static void ValidateRequest(CreateItemRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ValidationException("Title is required.");
        }

        if (request.Title.Length > MaxTitleLength)
        {
            throw new ValidationException($"Title length must be <= {MaxTitleLength} characters.");
        }

        if (request.Subject.Length > MaxSubjectLength)
        {
            throw new ValidationException($"Subject length must be <= {MaxSubjectLength} characters.");
        }

        if (request.Difficulty < MinDifficulty || request.Difficulty > MaxDifficulty)
        {
            throw new ValidationException(
                $"Difficulty must be between {MinDifficulty} and {MaxDifficulty}.");
        }

        if (request.EstimatedMinutes <= 0)
        {
            throw new ValidationException("EstimatedMinutes must be greater than 0.");
        }
    }
}

