using StudentProjects.Api.Models;

namespace StudentProjects.Api.DTOs;

public record CreateTeamRequest(string Name, string Topic, string Description, int LeaderId, int[] MemberIds);
public record TeamDto(Guid Id, string Name, string Topic, string Description, int LeaderId, UserDto[] Members, RequestStatus Status, DateTimeOffset CreatedAt);
public record UserDto(int Id, string Name, UserRole Role);
public record DecideRequestRequest(RequestStatus Status, string? Comment);
public record CreateStageRequest(string Name, string? GitHubUrl);
public record UpdateStageRequest(ProjectStageStatus Status);
public record ProjectStageDto(Guid Id, string Name, string? GitHubUrl, ProjectStageStatus Status, DateTimeOffset UpdatedAt);
public record FeedbackRequest(string Text, int? NumericGrade);
public record FeedbackDto(Guid Id, int AuthorId, string Text, int? NumericGrade, DateTimeOffset CreatedAt);
