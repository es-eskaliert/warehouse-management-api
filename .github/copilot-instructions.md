# Інструкції для GitHub Copilot (агент і code review)

## Проєкт
Web API «Система керування складом» (КПІ, ТА-43, бригада 6).
.NET 10, ASP.NET Core, xUnit, EF Core + PostgreSQL (Docker Compose), Swagger.

## Архітектура (не порушувати)
- `src/Inventory.Api/Controllers` — тонкі контролери: лише HTTP, без бізнес-правил.
- `src/Inventory.Api/Services` — уся бізнес-логіка (`InventoryService`, `ReplenishmentPolicy`).
- `src/Inventory.Api/Repositories` — доступ до даних через `IInventoryRepository`.
  Нові операції зберігання додавати в інтерфейс і в ОБИДВІ реалізації:
  `InMemoryInventoryRepository` (тести, запуск без Docker) та `EfInventoryRepository` (PostgreSQL).
- Помилки — доменні винятки з `InventoryExceptions.cs`; HTTP-коди задає `InventoryExceptionHandler`
  (404 NotFound, 409 нестача/дубль, 400 некоректні аргументи).
- DTO — `record` у `Dtos/Requests.cs` з атрибутами валідації.

## Правила розробки
1. TDD: спочатку тести в `tests/Inventory.Tests` (xUnit, `[Fact]`/`[Theory]`, AAA), потім код.
   Тести сервісу наслідують `InventoryTestBase`.
2. Перед комітом: `dotnet build` і `dotnet test` мають проходити.
3. XML-коментарі (`/// <summary>`) українською для публічних методів контролерів і сервісу.
4. Не змінювати поведінку існуючих ендпоінтів без потреби.

## Git і Pull Request
- Гілка: `feature/<JIRA-KEY>-<коротко>`, напр. `feature/FIR-12-product-search`.
- Коміти: Conventional Commits з ключем Jira: `test(FIR-12): ...`, `feat(FIR-12): ...`.
- Назва PR починається з ключа: `FIR-12: Пошук товарів за артикулом або назвою`.
- Опис PR за шаблоном `.github/pull_request_template.md`, з посиланням на Story в Jira.
- Цільова гілка — `main`. Зливає PR лише людина.

## Для code review звертати увагу
- чи покрито нову поведінку тестами, включно з граничними випадками;
- чи логіка в сервісі, а не в контролері;
- чи метод додано в обидві реалізації репозиторію;
- правильні HTTP-коди і валідація вхідних даних;
- null-безпека (`Nullable` увімкнено).
