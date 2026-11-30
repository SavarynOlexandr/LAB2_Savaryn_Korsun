using Microsoft.AspNetCore.Mvc;

namespace StudentProjects.Api.Controllers;

[ApiController]
[Route("api/status")]
public class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        Name = "Student Projects API",
        Environment = HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().EnvironmentName,
        CheckedAtUtc = DateTimeOffset.UtcNow
    });
}
