using Microsoft.EntityFrameworkCore;
using StudentProjects.Api.Data;
using StudentProjects.Api.DTOs;
using StudentProjects.Api.Models;

namespace StudentProjects.Api.Services;

public class ProjectService(StudentProjectsDbContext db)
{
    public async Task<(bool Ok, string? Error, Team? Team)> CreateTeamAsync(CreateTeamRequest request)
    {
        var name = request.Name?.Trim();
        var topic = request.Topic?.Trim();
        var description = request.Description?.Trim();
        if (string.IsNullOrWhiteSpace(name) || name.Length > 150)
            return (false, "Назва команди має містити від 1 до 150 символів.", null);
        if (string.IsNullOrWhiteSpace(topic) || topic.Length > 300)
            return (false, "Тема має містити від 1 до 300 символів.", null);
        if (string.IsNullOrWhiteSpace(description) || description.Length > 4000)
            return (false, "Опис має містити від 1 до 4000 символів.", null);

        var leader = await db.Users.FindAsync(request.LeaderId);
        if (leader is null || leader.Role == UserRole.Curator)
            return (false, "Вказано невідомого лідера команди.", null);
        if (request.MemberIds is null || request.MemberIds.Length == 0)
            return (false, "Команда повинна містити хоча б одного студента.", null);

        var memberIds = request.MemberIds.Distinct().Append(request.LeaderId).Distinct().ToArray();
        var users = await db.Users.Where(x => memberIds.Contains(x.Id) && x.Role != UserRole.Curator).ToListAsync();
        if (users.Count != memberIds.Length)
            return (false, "Список учасників містить невідомого користувача.", null);

        var team = new Team
        {
            Id = Guid.NewGuid(), Name = name, Topic = topic, Description = description,
            LeaderId = request.LeaderId, CreatedAt = DateTimeOffset.UtcNow
        };
        team.Members = users.Select(user => new TeamMember { UserId = user.Id, User = user }).ToList();
        var projectRequest = new ProjectRequest
        {
            Id = Guid.NewGuid(), Team = team, Status = RequestStatus.Pending, CreatedAt = DateTimeOffset.UtcNow
        };
        team.Requests.Add(projectRequest);
        db.Teams.Add(team);
        await db.SaveChangesAsync();
        return (true, null, team);
    }

    public async Task<Team?> GetTeamAsync(Guid id) =>
        await db.Teams.Include(x => x.Members).ThenInclude(x => x.User)
            .Include(x => x.Requests).Include(x => x.Stages).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<List<ProjectRequest>> GetRequestsAsync(RequestStatus? status) =>
        status is null
            ? await db.ProjectRequests.Include(x => x.Team).OrderByDescending(x => x.CreatedAt).ToListAsync()
            : await db.ProjectRequests.Include(x => x.Team).Where(x => x.Status == status).OrderByDescending(x => x.CreatedAt).ToListAsync();

    public async Task<(bool Ok, string? Error, ProjectRequest? Request)> DecideRequestAsync(Guid id, DecideRequestRequest request)
    {
        var projectRequest = await db.ProjectRequests.Include(x => x.Team).FirstOrDefaultAsync(x => x.Id == id);
        if (projectRequest is null) return (false, "Заявку не знайдено.", null);
        if (projectRequest.Status != RequestStatus.Pending)
            return (false, "Заявку вже розглянуто.", null);
        if (request.Status is not (RequestStatus.Approved or RequestStatus.Rejected))
            return (false, "Дозволені лише схвалення або відхилення заявки.", null);
        if (request.Status == RequestStatus.Rejected && string.IsNullOrWhiteSpace(request.Comment))
            return (false, "Для відхилення обов'язковий текст коментаря.", null);

        projectRequest.Status = request.Status;
        projectRequest.RejectionComment = request.Status == RequestStatus.Rejected ? request.Comment!.Trim() : null;
        projectRequest.DecidedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync();
        return (true, null, projectRequest);
    }

    public async Task<(bool Ok, string? Error, ProjectStage? Stage)> CreateStageAsync(Guid teamId, CreateStageRequest request)
    {
        var team = await db.Teams.FindAsync(teamId);
        if (team is null) return (false, "Команду не знайдено.", null);
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 200)
            return (false, "Назва етапу має містити від 1 до 200 символів.", null);
        if (!string.IsNullOrWhiteSpace(request.GitHubUrl) &&
            !Uri.TryCreate(request.GitHubUrl, UriKind.Absolute, out var uri))
            return (false, "GitHub посилання має бути коректною URL-адресою.", null);

        var stage = new ProjectStage
        {
            Id = Guid.NewGuid(), TeamId = teamId, Name = request.Name.Trim(),
            GitHubUrl = request.GitHubUrl?.Trim(), Status = ProjectStageStatus.Planned,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        db.ProjectStages.Add(stage);
        await db.SaveChangesAsync();
        return (true, null, stage);
    }

    public async Task<(bool Ok, string? Error, ProjectStage? Stage)> UpdateStageAsync(Guid stageId, UpdateStageRequest request)
    {
        var stage = await db.ProjectStages.FindAsync(stageId);
        if (stage is null) return (false, "Етап не знайдено.", null);
        var allowed = stage.Status == ProjectStageStatus.Planned
            ? request.Status == ProjectStageStatus.InProgress
            : stage.Status == ProjectStageStatus.InProgress && request.Status == ProjectStageStatus.Done;
        if (!allowed) return (false, "Некоректний перехід статусу етапу.", null);
        stage.Status = request.Status;
        stage.UpdatedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync();
        return (true, null, stage);
    }

    public async Task<(bool Ok, string? Error, Feedback? Item)> AddFeedbackAsync(Guid teamId, int authorId, FeedbackRequest request)
    {
        var team = await db.Teams.FindAsync(teamId);
        if (team is null) return (false, "Команду не знайдено.", null);
        var author = await db.Users.FindAsync(authorId);
        if (author is null || author.Role != UserRole.Curator)
            return (false, "Відгук може залишати лише куратор.", null);
        var text = request.Text?.Trim();
        if (string.IsNullOrWhiteSpace(text) || text.Length > 2000)
            return (false, "Відгук має містити від 1 до 2000 символів.", null);
        if (request.NumericGrade is < 0 or > 100)
            return (false, "Оцінка повинна бути в межах від 0 до 100.", null);

        var item = new Feedback
        {
            Id = Guid.NewGuid(), TeamId = teamId, AuthorId = authorId,
            Text = text, NumericGrade = request.NumericGrade, CreatedAt = DateTimeOffset.UtcNow
        };
        db.Feedbacks.Add(item);
        await db.SaveChangesAsync();
        return (true, null, item);
    }

    public async Task<List<Feedback>> GetFeedbackAsync(Guid teamId) =>
        await db.Feedbacks.Where(x => x.TeamId == teamId).OrderBy(x => x.CreatedAt).ToListAsync();
}
