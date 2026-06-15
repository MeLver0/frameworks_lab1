using StudyTasks.Api.Middleware;
using StudyTasks.Api.Repositories;
using StudyTasks.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI
builder.Services.AddSingleton<IItemRepository, InMemoryItemRepository>();
builder.Services.AddScoped<IItemService, ItemService>();

var app = builder.Build();

// Middleware pipeline:
// 1. Логирование запроса/ответа
// 2. Обработка исключений
// 3. Измерение производительности
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<PerformanceMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();

// Для интеграционных тестов
public partial class Program { }
