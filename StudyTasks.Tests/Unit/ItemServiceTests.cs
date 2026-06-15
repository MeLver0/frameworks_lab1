using System.Threading.Tasks;
using StudyTasks.Api.Dtos;
using StudyTasks.Api.Exceptions;
using StudyTasks.Api.Repositories;
using StudyTasks.Api.Services;
using Xunit;

namespace StudyTasks.Tests.Unit;

public class ItemServiceTests
{
    private readonly IItemRepository _repository;
    private readonly ItemService _service;

    public ItemServiceTests()
    {
        _repository = new InMemoryItemRepository();
        _service = new ItemService(_repository);
    }

    [Fact]
    public async Task Cannot_Create_Item_With_Empty_Title()
    {
        // Arrange
        var request = new CreateItemRequest
        {
            Title = "   ",
            Subject = "C#",
            Difficulty = 3,
            EstimatedMinutes = 30,
            IsCompleted = false
        };

        // Act
        var act = () => _service.CreateAsync(request);

        // Assert
        await Assert.ThrowsAsync<ValidationException>(act);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public async Task Cannot_Create_Item_With_Difficulty_Outside_Range(int difficulty)
    {
        // Arrange
        var request = new CreateItemRequest
        {
            Title = "Test task",
            Subject = "C#",
            Difficulty = difficulty,
            EstimatedMinutes = 30,
            IsCompleted = false
        };

        // Act
        var act = () => _service.CreateAsync(request);

        // Assert
        await Assert.ThrowsAsync<ValidationException>(act);
    }

    [Fact]
    public async Task Cannot_Create_Duplicate_Title_And_Subject()
    {
        // Arrange
        var request = new CreateItemRequest
        {
            Title = "Duplicate task",
            Subject = "UnitTesting",
            Difficulty = 3,
            EstimatedMinutes = 45,
            IsCompleted = false
        };

        // Act
        await _service.CreateAsync(request);
        var act = () => _service.CreateAsync(request);

        // Assert
        await Assert.ThrowsAsync<ConflictException>(act);
    }

    [Fact]
    public async Task Cannot_Create_Item_With_Too_Long_EstimatedMinutes()
    {
        // Arrange
        var request = new CreateItemRequest
        {
            Title = "Very long task",
            Subject = "C#",
            Difficulty = 3,
            EstimatedMinutes = 481,
            IsCompleted = false
        };

        // Act
        var act = () => _service.CreateAsync(request);

        // Assert
        await Assert.ThrowsAsync<ValidationException>(act);
    }
}

