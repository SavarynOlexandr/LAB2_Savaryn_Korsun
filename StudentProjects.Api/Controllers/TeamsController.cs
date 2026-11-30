using Microsoft.AspNetCore.Mvc;
using StudentProjects.Api.DTOs;
using StudentProjects.Api.Models;
using StudentProjects.Api.Services;

namespace StudentProjects.Api.Controllers;

[ApiController]
[Route("api/teams")]
public class TeamsController(ProjectService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTeamRequest request)
    {
        var result = await service.CreateTeamAsync(request);
        if (!result.Ok) return BadRequest(new { error = result.Error });
        var team = result.Team!;
        var status = team.Requests.First().Status;
        var members = team.Members.Select(x => new UserDto(x.User!.Id, x.User.Name, x.User.Role)).ToArray();
        return CreatedAtAction(nameof(GetById), new { id = team.Id },
            new TeamDto(team.Id, team.Name, team.Topic, team.Description, team.LeaderId, members, status, team.CreatedAt));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var team = await service.GetTeamAsync(id);
        if (team is null) return NotFound();
        var status = team.Requests.FirstOrDefault()?.Status ?? RequestStatus.Pending;
        var members = team.Members.Select(x => new UserDto(x.User!.Id, x.User.Name, x.User.Role)).ToArray();
        return Ok(new TeamDto(team.Id, team.Name, team.Topic, team.Description, team.LeaderId, members, status, team.CreatedAt));
    }

    [HttpPost("{id:guid}/stages")]
    public async Task<IActionResult> CreateStage(Guid id, [FromBody] CreateStageRequest request)
    {
        var result = await service.CreateStageAsync(id, request);
        if (!result.Ok && result.Error == "Команду не знайдено.") return NotFound(new { error = result.Error });
        if (!result.Ok) return BadRequest(new { error = result.Error });
        var stage = result.Stage!;
        return CreatedAtAction(nameof(GetStages), new { id }, new ProjectStageDto(stage.Id, stage.Name, stage.GitHubUrl, stage.Status, stage.UpdatedAt));
    }

    [HttpGet("{id:guid}/stages")]
    public async Task<IActionResult> GetStages(Guid id)
    {
        var team = await service.GetTeamAsync(id);
        if (team is null) return NotFound();
        var stages = team.Stages.OrderBy(x => x.UpdatedAt)
            .Select(x => new ProjectStageDto(x.Id, x.Name, x.GitHubUrl, x.Status, x.UpdatedAt));
        return Ok(stages);
    }

    [HttpPatch("stages/{stageId:guid}")]
    public async Task<IActionResult> UpdateStage(Guid stageId, [FromBody] UpdateStageRequest request)
    {
        var result = await service.UpdateStageAsync(stageId, request);
        if (!result.Ok && result.Error == "Етап не знайдено.") return NotFound(new { error = result.Error });
        if (!result.Ok) return Conflict(new { error = result.Error });
        var stage = result.Stage!;
        return Ok(new ProjectStageDto(stage.Id, stage.Name, stage.GitHubUrl, stage.Status, stage.UpdatedAt));
    }

    [HttpPost("{id:guid}/feedback")]
    public async Task<IActionResult> AddFeedback(Guid id, [FromHeader(Name = "X-User-Id")] int authorId, [FromBody] FeedbackRequest request)
    {
        var result = await service.AddFeedbackAsync(id, authorId, request);
        if (!result.Ok && result.Error is "Команду не знайдено.") return NotFound(new { error = result.Error });
        if (!result.Ok) return BadRequest(new { error = result.Error });
        var item = result.Item!;
        return CreatedAtAction(nameof(GetFeedback), new { id },
            new FeedbackDto(item.Id, item.AuthorId, item.Text, item.NumericGrade, item.CreatedAt));
    }

    [HttpGet("{id:guid}/feedback")]
    public async Task<IActionResult> GetFeedback(Guid id)
    {
        var team = await service.GetTeamAsync(id);
        if (team is null) return NotFound();
        var items = await service.GetFeedbackAsync(id);
        return Ok(items.Select(x => new FeedbackDto(x.Id, x.AuthorId, x.Text, x.NumericGrade, x.CreatedAt)));
    }
}
