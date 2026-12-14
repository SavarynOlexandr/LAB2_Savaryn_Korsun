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

## CI/CD — лабораторна робота №4

### Автоматична перевірка

Workflow `.github/workflows/ci-cd.yml` запускається для Pull Request у `main` і для push у `main`. Він встановлює .NET 9, відновлює залежності, збирає solution у Release та запускає xUnit-тести. Публікація Docker image виконується лише після успішного build-and-test на `main`.

### Docker та GHCR

Для контейнеризації використовується багатостадійний `StudentProjects.Api/Dockerfile`, який також використовується в `docker-compose.yaml`. На Pull Request workflow перевіряє збірку образу; після успішної перевірки push у `main` публікує образ до GitHub Container Registry (`ghcr.io`) з тегами `latest` та SHA коміту. Для цього використовується `GITHUB_TOKEN` з дозволом `packages: write`.

### Jira через MCP

Конфігурація `.vscode/mcp.json` підключає Atlassian MCP Server через Docker до Jira `ta41-2026-team-5.atlassian.net`. VS Code запитує API token як пароль; він не зберігається у файлі. Для роботи потрібен Docker Desktop.

Після злиття Pull Request workflow `.github/workflows/jira-update.yml` додає до Jira issue коментар із посиланням на Pull Request. У GitHub Settings → Secrets and variables → Actions потрібно створити secrets `JIRA_BASE_URL`, `JIRA_EMAIL`, `JIRA_API_TOKEN`, а в Repository variables — `JIRA_ISSUE_KEY` зі значенням `T2T5-6`.

### Copilot Agent та AI Code Review

Файл `.github/copilot-instructions.md` задає Copilot контекст проєкту, правила реалізації, тестування та роботи з Jira. У VS Code відкрийте Copilot Chat в режимі Agent, дозвольте використання Atlassian MCP і попросіть прочитати issue `T2T5-6`, проаналізувати відповідні вимоги та код, запропонувати план і виконати зміни. Перед створенням Pull Request перегляньте diff і результати тестів.

Copilot Code Review потрібно ввімкнути в налаштуваннях GitHub/Copilot для репозиторію та викликати для створеного Pull Request. Саме рев'ю виконується сервісом Copilot, а не цим GitHub Actions workflow.
