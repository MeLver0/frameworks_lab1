using StudyTasks.Api.Models;

namespace StudyTasks.Api.Repositories;

// Простейший in-memory репозиторий для учебных задач.
public interface IItemRepository
{
    Task<IReadOnlyCollection<Item>> GetAllAsync(
        string? subject = null,
        bool? isCompleted = null,
        string? sortBy = null);

    Task<Item?> GetByIdAsync(int id);

    // Создаёт новый элемент и возвращает его с присвоенным Id.
    Task<Item> CreateAsync(Item item);

    // Проверка дубликата по связке Title + Subject.
    Task<bool> ExistsByTitleAndSubjectAsync(string title, string subject);
}

