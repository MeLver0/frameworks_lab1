## StudyTasks Api

Мини веб-служба на ASP.NET Core для хранения каталога учебных задач в памяти процесса.

### Предметная область

Сервис управляет списком учебных задач (`Item`):

- `Id` — идентификатор задачи
- `Title` — название задачи
- `Subject` — предметная область / тема
- `Difficulty` — сложность от 1 до 5
- `EstimatedMinutes` — оценка времени в минутах
- `IsCompleted` — флаг завершённости

### Архитектура проекта

- `Models` — доменная модель (`Item`)
- `Dtos` — DTO для запросов/ответов (`CreateItemRequest`, `ItemResponse`, `ErrorResponse`)
- `Repositories` — in-memory репозиторий (`IItemRepository`, `InMemoryItemRepository`)
- `Services` — бизнес-логика, валидация и правила предметной области (`IItemService`, `ItemService`)
- `Exceptions` — собственные исключения с HTTP-кодами (`ApiException`, `NotFoundException`, `ValidationException`, `ConflictException`)
- `Middleware` — три отдельных middleware:
  - логирование запроса/ответа;
  - обработка исключений и единый формат ошибок;
  - измерение времени выполнения запроса.
- `Controllers` — тонкий контроллер `ItemsController`, который просто делегирует работу сервису.

Бизнес-логика вынесена в сервис, чтобы:

- её можно было легко тестировать unit-тестами;
- контроллеры оставались простыми и не зависели от деталей хранения данных.

### Маршрутизация и конвейер middleware

Используется классический Web API с атрибутной маршрутизацией:

- `GET /api/items`
- `GET /api/items/{id}`
- `POST /api/items`

Конвейер middleware:

1. `RequestLoggingMiddleware` — пишет в лог метод, путь, статус и `requestId`.
2. `ExceptionHandlingMiddleware` — перехватывает исключения и возвращает единый JSON-ответ.
3. `PerformanceMiddleware` — измеряет время обработки запроса и логирует его в миллисекундах.

Такой порядок позволяет:

- логировать начало и конец запроса;
- централизованно обрабатывать все ошибки;
- измерять производительность без изменения контроллеров.

### Формат ошибок

Все ошибки возвращаются в виде JSON:

```json
{
  "errorCode": "validation_error",
  "message": "Title is required.",
  "requestId": "..."
}
```

Поля:

- `errorCode` — машинно-читаемый код ошибки;
- `message` — человеко-читаемое сообщение;
- `requestId` — идентификатор запроса (`HttpContext.TraceIdentifier`), чтобы проще искать ошибки в логах.

### Правила валидации

При создании задачи (`POST /api/items`):

1. `Title` не должен быть пустым или состоять только из пробелов.
2. `Difficulty` должен быть в диапазоне от `1` до `5`.
3. `EstimatedMinutes` должен быть больше `0`.
4. Длина `Title` не должна превышать `100` символов.
5. Длина `Subject` не должна превышать `50` символов.

Нарушение этих правил приводит к `ValidationException` и статусу `400 Bad Request`.

### Правила предметной области

1. Нельзя создать задачу с одинаковыми `Title` + `Subject`, если такая уже есть.
   - Возвращается `409 Conflict` и ошибка с кодом `item_already_exists`.
2. Нельзя создать задачу, если `EstimatedMinutes > 480` (слишком большая задача на один день).
   - Возвращается `400 Bad Request` и ошибка с кодом `business_rule_violation`.

### In-memory repository

Данные хранятся в памяти процесса в `ConcurrentDictionary<int, Item>`:

- есть начальные тестовые данные (3 задачи);
- идёт потокобезопасное присвоение `Id` через `Interlocked.Increment`;
- репозиторий зарегистрирован как `Singleton`, чтобы данные сохранялись между запросами.

Такого подхода достаточно для учебной задачи без базы данных.

### Как запустить проект

1. Установить .NET 8 SDK.
2. В корне проекта:

```bash
dotnet restore
dotnet build
dotnet run --project StudyTasks.Api
```

По умолчанию Kestrel поднимет приложение на портах вроде `http://localhost:5000` или `http://localhost:5180` (см. вывод `dotnet run`).

### Как запустить тесты

В корне решения:

```bash
dotnet test
```

Будут выполнены:

- unit-тесты сервиса;
- интеграционные тесты API через `WebApplicationFactory`.

### Что покрывают unit-тесты

Unit-тесты находятся в проекте `StudyTasks.Tests` в классе `ItemServiceTests` и проверяют основные правила валидации и предметной области:

- **Нельзя создать задачу с пустым `Title`**: тест `Cannot_Create_Item_With_Empty_Title` передаёт строку из пробелов и ожидает `ValidationException` с кодом `validation_error`.
- **Нельзя создать задачу с `Difficulty` вне диапазона 1–5**: тест `Cannot_Create_Item_With_Difficulty_Outside_Range` прогоняется для значений `0` и `6` и в обоих случаях ожидает `ValidationException`.
- **Нельзя создать дубликат по `Title + Subject`**: тест `Cannot_Create_Duplicate_Title_And_Subject` сначала создаёт задачу, затем пытается создать такую же и ожидает `ConflictException` с кодом `item_already_exists`.
- **Нельзя создать задачу с `EstimatedMinutes > 480`**: тест `Cannot_Create_Item_With_Too_Long_EstimatedMinutes` проверяет правило предметной области и ожидает `ValidationException` с кодом `business_rule_violation`.

Эти тесты демонстрируют, что бизнес-логика живёт в `ItemService`, а не в контроллере, и может тестироваться отдельно от веб-слоя.

### Примеры curl-команд

Получить все задачи:

```bash
curl http://localhost:5000/api/items
```

Получить задачу по идентификатору:

```bash
curl http://localhost:5000/api/items/1
```

Создать новую задачу:

```bash
curl -X POST http://localhost:5000/api/items \
  -H "Content-Type: application/json" \
  -d "{\"title\":\"Изучить ASP.NET Core middleware\",\"subject\":\"Frameworks\",\"difficulty\":3,\"estimatedMinutes\":90,\"isCompleted\":false}"
```

Пример ошибочного запроса (пустой `title`):

```bash
curl -X POST http://localhost:5000/api/items \
  -H "Content-Type: application/json" \
  -d "{\"title\":\"   \",\"subject\":\"Frameworks\",\"difficulty\":3,\"estimatedMinutes\":90,\"isCompleted\":false}"
```

Ожидаемый ответ:

```json
{
  "errorCode": "validation_error",
  "message": "Title is required.",
  "requestId": "..."
}
```

Также можно использовать query-параметры для фильтрации и сортировки:

```bash
curl "http://localhost:5000/api/items?subject=Frameworks&isCompleted=false&sortBy=estimatedMinutes"
```

