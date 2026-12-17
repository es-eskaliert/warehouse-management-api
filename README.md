# Warehouse Management API (ЛР №2)

Web API системи керування складом. КПІ ім. Ігоря Сікорського, група ТА-43, бригада 6.
Реалізує Epic 1 з Jira (проєкт FIR): створення .NET-проєкту, основні функції, модульні тести та TDD.

## Технології
- .NET 10, ASP.NET Core Web API, Swagger (Swashbuckle)
- xUnit (модульні тести)
- Сховище в пам'яті (`InMemoryInventoryRepository`) за інтерфейсом `IInventoryRepository`

## Структура
```
WarehouseManagement.sln
src/Inventory.Api/         Web API
  Models/                  Product, Warehouse, StockOperation, ReplenishmentRequest
  Repositories/            IInventoryRepository, InMemoryInventoryRepository
  Services/                IInventoryService, InventoryService, ReplenishmentPolicy, винятки
  Controllers/             Products, Warehouses, Stock
  Middleware/              InventoryExceptionHandler (ProblemDetails)
tests/Inventory.Tests/     xUnit-тести (28 тестів)
```

## User Stories → код
| Story | Опис | Тести |
|---|---|---|
| US-1 | Створення товарів і складів | `ProductTests` |
| US-2 | Надходження, списання, переміщення між складами | `StockMovementTests` |
| US-3 | Облік залишків, перевірка доступної кількості | `AvailabilityTests` |
| US-4 | Мінімальний залишок, автозапит на поповнення, історія операцій | `ReplenishmentAndHistoryTests` |

## Запуск
```bash
dotnet run --project src/Inventory.Api      # Swagger: http://localhost:5080/swagger
dotnet test                                  # модульні тести
```
У Visual Studio: відкрити `WarehouseManagement.sln`, F5 — API, «Тест → Запустити всі тести» — тести.

## API
| Метод | Шлях | Опис |
|---|---|---|
| GET/POST | `/api/products` | список / створення товару |
| GET | `/api/products?search=<текст>` | пошук товарів за артикулом або назвою (FIR-35) |
| GET | `/api/products/{id}` | товар |
| PUT | `/api/products/{id}/minimum-stock` | мінімальний залишок |
| GET | `/api/products/{id}/stock` | залишки по складах |
| GET/POST | `/api/warehouses` | список / створення складу |
| POST | `/api/stock/receipts` | надходження |
| POST | `/api/stock/write-offs` | списання |
| POST | `/api/stock/transfers` | переміщення |
| GET | `/api/stock/availability?productId&warehouseId&quantity` | перевірка доступності |
| GET | `/api/stock/history?productId&warehouseId` | історія операцій |
| GET | `/api/stock/replenishment-requests?openOnly=true` | запити на поповнення |

Помилки повертаються як ProblemDetails: 400 (некоректні дані), 404 (не знайдено), 409 (нестача товару, дубль артикулу).

## TDD
Історія комітів показує цикл Red → Green → Refactor:
1. `test: ... [TDD RED]`: тести і заглушка сервісу, тести падають;
2. `feat: ... [TDD GREEN]`: мінімальна реалізація, усі тести проходять;
3. `refactor: ... [TDD REFACTOR]`: винесено `ReplenishmentPolicy`, прибрано дублювання, тести зелені.

---

# ЛР №3: Docker Compose (API + PostgreSQL + pgAdmin)

## Компоненти
| Сервіс | Образ | Порт на хості | Призначення |
|---|---|---|---|
| `api` | збирається з `src/Inventory.Api/Dockerfile` | `${API_PORT}` (8080) | Web API з ЛР2, працює з PostgreSQL через EF Core |
| `db` | `postgres:17-alpine` | не публікується | база даних, дані у volume `pgdata` |
| `pgadmin` | `dpage/pgadmin4` | `${PGADMIN_PORT}` (5050) | адміністрування БД, сервер «Warehouse DB» додано заздалегідь |

Усі сервіси в одній bridge-мережі `backend`; API звертається до бази за ім'ям сервісу `db`.
Порт PostgreSQL назовні не відкритий: доступ до нього мають лише контейнери мережі.

## Налаштування
Паролі та параметри підключення задаються у `.env` (шаблон — `.env.example`, сам `.env` у git не потрапляє):
```bash
cp .env.example .env    # Windows: copy .env.example .env
```

## Запуск
```bash
docker compose up -d --build
docker compose ps
```
- Swagger: http://localhost:8080/swagger
- Стан: http://localhost:8080/health
- pgAdmin: http://localhost:5050 (сервер «Warehouse DB», пароль — `POSTGRES_PASSWORD` з `.env`)

## Перевірка збереження даних
```bash
# створити склад і товар через Swagger, потім:
docker compose down          # контейнери видаляються, volume залишається
docker compose up -d
# GET /api/products повертає ті самі дані
docker compose down -v       # лише так дані видаляються разом із volume
```

---

# ЛР №4: Copilot Agent, MCP і GitHub Actions

| Що | Де |
|---|---|
| MCP-сервери для Copilot (Jira, GitHub) | `.vscode/mcp.json` |
| Правила для агента і AI code review | `.github/copilot-instructions.md` |
| Шаблон Pull Request з посиланням на Jira | `.github/pull_request_template.md` |
| CI на кожен PR: build, test, docker build | `.github/workflows/ci.yml` |
| Публікація образу в GHCR після злиття в main | `.github/workflows/publish.yml` |
| Коментар і статус Story в Jira за подіями PR | `.github/workflows/jira-sync.yml` |
| Текст Story для Jira | `docs/lr4/JIRA_STORY.md` |
| Запити до Copilot Agent | `docs/lr4/COPILOT_PROMPTS.md` |

Секрети репозиторію для `jira-sync.yml`: `JIRA_BASE_URL` (`https://ta43-2026-team-6.atlassian.net`),
`JIRA_USER_EMAIL`, `JIRA_API_TOKEN` (https://id.atlassian.com/manage-profile/security/api-tokens).

Образ після злиття: `docker pull ghcr.io/<owner>/<repo>:latest`.
