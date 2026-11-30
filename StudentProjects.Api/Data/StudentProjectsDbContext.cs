using Microsoft.EntityFrameworkCore;
using StudentProjects.Api.Models;

namespace StudentProjects.Api.Data;

public class StudentProjectsDbContext(DbContextOptions<StudentProjectsDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<ProjectRequest> ProjectRequests => Set<ProjectRequest>();
    public DbSet<ProjectStage> ProjectStages => Set<ProjectStage>();
    public DbSet<Feedback> Feedbacks => Set<Feedback>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "Студент Олександр", Role = UserRole.TeamLeader },
            new User { Id = 2, Name = "Студент Марія", Role = UserRole.Student },
            new User { Id = 3, Name = "Куратор Ірина", Role = UserRole.Curator });

        modelBuilder.Entity<Team>().Property(x => x.Name).HasMaxLength(150);
        modelBuilder.Entity<Team>().Property(x => x.Topic).HasMaxLength(300);
        modelBuilder.Entity<Team>().Property(x => x.Description).HasMaxLength(4000);
        modelBuilder.Entity<ProjectStage>().Property(x => x.Name).HasMaxLength(200);
        modelBuilder.Entity<Feedback>().Property(x => x.Text).HasMaxLength(2000);

        modelBuilder.Entity<Team>()
            .HasMany(x => x.Members).WithOne(x => x.Team).HasForeignKey(x => x.TeamId);
        modelBuilder.Entity<Team>()
            .HasMany(x => x.Stages).WithOne(x => x.Team).HasForeignKey(x => x.TeamId);
        modelBuilder.Entity<Team>()
            .HasOne(x => x.Leader).WithMany().HasForeignKey(x => x.LeaderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
