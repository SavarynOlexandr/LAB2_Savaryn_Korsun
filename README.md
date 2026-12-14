# Student Projects API

REST API для керування студентськими проєктами та командами. Реалізовано як лабораторну роботу за аналогією з прикладною Helpdesk API-архітектурою.

## Функціональність

- Створення команди, теми та опису курсового або командного проєкту.
- Додавання учасників до команди.
- Створення заявки та її перегляд куратором.
- Схвалення або відхилення заявки з обов'язковим коментарем.
- Створення етапів виконання та посилань на GitHub.
- Послідовна зміна етапу: `Planned` -> `InProgress` -> `Done`.
- Текстовий відгук і числова оцінка від куратора.

## Запуск

Для локального запуску без SQL Server API використовує EF Core InMemory у середовищі Development:

```powershell
dotnet restore StudentProjects.sln
dotnet run --project StudentProjects.Api
```

Swagger UI доступний за адресою `/swagger`. При запуску з Visual Studio (профіль `https` або `http`) браузер відкриває його автоматично: `https://localhost:7052/swagger` або `http://localhost:5171/swagger`.

Проєкт націлений на .NET 9, але завдяки `RollForward=Major` запускається й на новішому .NET (наприклад, 10), якщо .NET 9 не встановлено.

Для SQL Server задайте рядок підключення у змінній середовища:

```powershell
$env:ConnectionStrings__StudentProjectsDatabase = "Server=(local)\SQLEXPRESS;Database=StudentProjectsDb;Integrated Security=True;TrustServerCertificate=True;"
dotnet run --project StudentProjects.Api
```

## Основні маршрути

- `POST /api/teams` — створити команду та заявку.
- `GET /api/teams/{id}` — отримати команду.
- `GET /api/requests?status=Pending` — отримати заявки.
- `PATCH /api/requests/{id}/decision` — схвалити або відхилити заявку.
- `POST /api/teams/{id}/stages` — створити етап.
- `PATCH /api/teams/stages/{stageId}` — змінити статус етапу.
- `POST /api/teams/{id}/feedback` — додати відгук куратором, заголовок `X-User-Id: 3`.
- `GET /api/teams/{id}/feedback` — переглянути відгуки.
- `GET /api/status` — перевірити стан API.

## Початкові користувачі

- `1` — лідер команди;
- `2` — студент;
- `3` — куратор.

## Тестування

```powershell
dotnet test StudentProjects.sln
```

## Файли інтеграції (MCP)

Для зручного пошуку шість файлів лабораторної роботи зібрані в кореневій папці `MCP`:

- `MCP/ci-cd.yml` — перевірка .NET і публікація Docker image у GHCR.
- `MCP/jira-update.yml` — коментар у Jira після злиття Pull Request.
- `MCP/copilot-instructions.md` — інструкції для Copilot Agent.
- `MCP/mcp.json` — конфігурація Atlassian MCP для VS Code.
- `MCP/Dockerfile` і `MCP/.dockerignore` — файли збірки Docker image.

**Примітка:** файли переміщені для зручного зберігання й більше не підхоплюються автоматично: GitHub Actions шукає workflow у `.github/workflows`, VS Code — MCP-конфіг у `.vscode/mcp.json`, а Copilot — інструкції у `.github/copilot-instructions.md`. Відповідно, ці інтеграції зараз не активні. Dockerfile також збережений у `MCP` як файл лабораторної роботи, а не в початковому шляху проєкту API.
