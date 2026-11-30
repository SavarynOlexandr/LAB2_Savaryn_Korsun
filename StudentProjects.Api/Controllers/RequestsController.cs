using Microsoft.AspNetCore.Mvc;
using StudentProjects.Api.DTOs;
using StudentProjects.Api.Models;
using StudentProjects.Api.Services;

namespace StudentProjects.Api.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestsController(ProjectService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] RequestStatus? status)
    {
        var requests = await service.GetRequestsAsync(status);
        return Ok(requests.Select(x => new
        {
            x.Id,
            x.TeamId,
            TeamName = x.Team?.Name,
            x.Status,
            x.RejectionComment,
            x.CreatedAt,
            x.DecidedAt
        }));
    }

    [HttpPatch("{id:guid}/decision")]
    public async Task<IActionResult> Decide(Guid id, [FromBody] DecideRequestRequest request)
    {
        var result = await service.DecideRequestAsync(id, request);
        if (!result.Ok && result.Error == "Заявку не знайдено.") return NotFound(new { error = result.Error });
        if (!result.Ok) return Conflict(new { error = result.Error });
        var item = result.Request!;
        return Ok(new
        {
            item.Id, item.TeamId, item.Status, item.RejectionComment, item.CreatedAt, item.DecidedAt
        });
    }
}
