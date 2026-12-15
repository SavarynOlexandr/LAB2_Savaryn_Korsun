# Copilot instructions

## Project

- This repository contains the StudentProjects ASP.NET Core Web API and its xUnit tests.
- The solution is `StudentProjects.sln`; the API targets .NET 9.
- Follow the existing controller, service, DTO, and EF Core patterns.

## Jira and implementation workflow

- Use the Atlassian MCP server to read the selected Jira issue, including its description and acceptance criteria, before proposing implementation.
- Summarize the issue and acceptance criteria, inspect the relevant code, and present a concise plan before editing.
- Implement only the requested story and add or update focused automated tests.
- Run `dotnet test StudentProjects.sln` and report the result before finishing.
- When asked to prepare a pull request, use a separate branch and include the Jira issue key in the branch name, commits, and pull request title or body. Do not merge the pull request.
- Update Jira with the pull request link when requested. Do not claim that a remote operation succeeded unless it actually did.

## Quality and safety

- Keep changes small, preserve existing behavior, and avoid unrelated refactoring.
- Never add credentials, API tokens, or `.env` contents to source control.
- Do not change the database provider, public API contracts, or deployment behavior unless the issue requires it.
