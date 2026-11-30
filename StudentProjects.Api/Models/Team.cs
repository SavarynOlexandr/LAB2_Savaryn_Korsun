namespace StudentProjects.Api.Models;

public class Team
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int LeaderId { get; set; }
    public User? Leader { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public ICollection<TeamMember> Members { get; set; } = new List<TeamMember>();
    public ICollection<ProjectRequest> Requests { get; set; } = new List<ProjectRequest>();
    public ICollection<ProjectStage> Stages { get; set; } = new List<ProjectStage>();
}
