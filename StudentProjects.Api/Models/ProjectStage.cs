namespace StudentProjects.Api.Models;

public class ProjectStage
{
    public Guid Id { get; set; }
    public Guid TeamId { get; set; }
    public Team? Team { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? GitHubUrl { get; set; }
    public ProjectStageStatus Status { get; set; } = ProjectStageStatus.Planned;
    public DateTimeOffset UpdatedAt { get; set; }
}
