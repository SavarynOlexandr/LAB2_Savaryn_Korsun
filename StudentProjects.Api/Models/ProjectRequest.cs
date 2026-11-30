namespace StudentProjects.Api.Models;

public class ProjectRequest
{
    public Guid Id { get; set; }
    public Guid TeamId { get; set; }
    public Team? Team { get; set; }
    public RequestStatus Status { get; set; } = RequestStatus.Pending;
    public string? RejectionComment { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? DecidedAt { get; set; }
}
