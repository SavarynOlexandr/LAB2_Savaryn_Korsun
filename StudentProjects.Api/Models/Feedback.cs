namespace StudentProjects.Api.Models;

public class Feedback
{
    public Guid Id { get; set; }
    public Guid TeamId { get; set; }
    public Team? Team { get; set; }
    public int AuthorId { get; set; }
    public User? Author { get; set; }
    public string Text { get; set; } = string.Empty;
    public int? NumericGrade { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
