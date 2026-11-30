using Microsoft.EntityFrameworkCore;
using StudentProjects.Api.Data;
using StudentProjects.Api.DTOs;
using StudentProjects.Api.Models;
using StudentProjects.Api.Services;

namespace StudentProjects.UnitTests;

public class ProjectServiceTests
{
    private static (StudentProjectsDbContext Db, ProjectService Service) Create()
    {
        var options = new DbContextOptionsBuilder<StudentProjectsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var db = new StudentProjectsDbContext(options);
        db.Users.AddRange(
            new User { Id = 1, Name = "Лідер", Role = UserRole.TeamLeader },
            new User { Id = 2, Name = "Студент", Role = UserRole.Student },
            new User { Id = 3, Name = "Куратор", Role = UserRole.Curator });
        db.SaveChanges();
        return (db, new ProjectService(db));
    }

    [Fact]
    public async Task CreateTeamCreatesPendingRequestAndMembers()
    {
        var (db, service) = Create();
        var result = await service.CreateTeamAsync(
            new CreateTeamRequest("CodeCraft", "Система проєктів", "Опис проєкту", 1, [1, 2]));

        Assert.True(result.Ok);
        Assert.NotNull(result.Team);
        Assert.Equal(2, result.Team.Members.Count);
        Assert.Equal(RequestStatus.Pending, result.Team.Requests.Single().Status);
    }

    [Fact]
    public async Task CuratorCanRejectRequestOnlyWithComment()
    {
        var (db, service) = Create();
        var team = await service.CreateTeamAsync(
            new CreateTeamRequest("Team", "Topic", "Description", 1, [2]));
        var request = team.Team!.Requests.Single();

        var withoutComment = await service.DecideRequestAsync(request.Id,
            new DecideRequestRequest(RequestStatus.Rejected, " "));
        var withComment = await service.DecideRequestAsync(request.Id,
            new DecideRequestRequest(RequestStatus.Rejected, "Потрібно уточнити тему"));

        Assert.False(withoutComment.Ok);
        Assert.True(withComment.Ok);
        Assert.Equal(RequestStatus.Rejected, withComment.Request!.Status);
    }

    [Fact]
    public async Task ProjectStageTransitionsAreSequential()
    {
        var (db, service) = Create();
        var team = await service.CreateTeamAsync(
            new CreateTeamRequest("Team", "Topic", "Description", 1, [2]));
        var stage = await service.CreateStageAsync(team.Team!.Id,
            new CreateStageRequest("Аналіз вимог", "https://github.com/example/project"));

        var started = await service.UpdateStageAsync(stage.Stage!.Id,
            new UpdateStageRequest(ProjectStageStatus.InProgress));
        var done = await service.UpdateStageAsync(stage.Stage.Id,
            new UpdateStageRequest(ProjectStageStatus.Done));

        Assert.True(started.Ok);
        Assert.True(done.Ok);
        Assert.Equal(ProjectStageStatus.Done, done.Stage!.Status);
    }

    [Fact]
    public async Task FeedbackRequiresCuratorAndValidGrade()
    {
        var (db, service) = Create();
        var team = await service.CreateTeamAsync(
            new CreateTeamRequest("Team", "Topic", "Description", 1, [2]));

        var studentFeedback = await service.AddFeedbackAsync(team.Team!.Id, 2,
            new FeedbackRequest("Коментар", 80));
        var curatorFeedback = await service.AddFeedbackAsync(team.Team.Id, 3,
            new FeedbackRequest("Добре виконання", 90));

        Assert.False(studentFeedback.Ok);
        Assert.True(curatorFeedback.Ok);
        Assert.Equal(90, curatorFeedback.Item!.NumericGrade);
    }
}
