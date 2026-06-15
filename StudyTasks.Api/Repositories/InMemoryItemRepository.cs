using System.Collections.Concurrent;
using System.Threading;
using StudyTasks.Api.Models;

namespace StudyTasks.Api.Repositories;

public class InMemoryItemRepository : IItemRepository
{
    private readonly ConcurrentDictionary<int, Item> _items = new();
    private int _currentId;

    public InMemoryItemRepository()
    {
        // Начальные тестовые данные
        var seedItems = new[]
        {
            new Item
            {
                Id = 1,
                Title = "Решить 10 задач по циклам",
                Subject = "C# Basics",
                Difficulty = 2,
                EstimatedMinutes = 60,
                IsCompleted = false
            },
            new Item
            {
                Id = 2,
                Title = "Разобрать ASP.NET Core middleware",
                Subject = "Frameworks",
                Difficulty = 3,
                EstimatedMinutes = 90,
                IsCompleted = false
            },
            new Item
            {
                Id = 3,
                Title = "Повторить основы ООП",
                Subject = "OOP",
                Difficulty = 2,
                EstimatedMinutes = 45,
                IsCompleted = true
            }
        };

        foreach (var item in seedItems)
        {
            _items[item.Id] = item;
        }

        _currentId = seedItems.Max(i => i.Id);
    }

    public Task<IReadOnlyCollection<Item>> GetAllAsync(
        string? subject = null,
        bool? isCompleted = null,
        string? sortBy = null)
    {
        IEnumerable<Item> query = _items.Values;

        if (!string.IsNullOrWhiteSpace(subject))
        {
            query = query.Where(i =>
                string.Equals(i.Subject, subject, StringComparison.OrdinalIgnoreCase));
        }

        if (isCompleted.HasValue)
        {
            query = query.Where(i => i.IsCompleted == isCompleted.Value);
        }

        query = sortBy?.ToLowerInvariant() switch
        {
            "title" => query.OrderBy(i => i.Title),
            "difficulty" => query.OrderBy(i => i.Difficulty),
            "estimatedminutes" => query.OrderBy(i => i.EstimatedMinutes),
            _ => query.OrderBy(i => i.Id)
        };

        var result = query.ToList().AsReadOnly();
        return Task.FromResult<IReadOnlyCollection<Item>>(result);
    }

    public Task<Item?> GetByIdAsync(int id)
    {
        _items.TryGetValue(id, out var item);
        return Task.FromResult(item);
    }

    public Task<Item> CreateAsync(Item item)
    {
        // Потокобезопасное присвоение нового Id
        var id = Interlocked.Increment(ref _currentId);
        item.Id = id;

        // Потокобезопасное добавление в словарь
        _items[id] = item;
        return Task.FromResult(item);
    }

    public Task<bool> ExistsByTitleAndSubjectAsync(string title, string subject)
    {
        var exists = _items.Values.Any(i =>
            string.Equals(i.Title, title, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(i.Subject, subject, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(exists);
    }
}

