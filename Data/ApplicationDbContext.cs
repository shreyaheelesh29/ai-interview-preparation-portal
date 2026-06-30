using AIInterviewPreparationPortal.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AIInterviewPreparationPortal.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<InterviewQuestion> InterviewQuestions => Set<InterviewQuestion>();

    public DbSet<MockInterview> MockInterviews => Set<MockInterview>();

    public DbSet<InterviewResponse> InterviewResponses => Set<InterviewResponse>();

    public DbSet<ResumeDocument> ResumeDocuments => Set<ResumeDocument>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<MockInterview>()
            .HasMany(interview => interview.Responses)
            .WithOne(response => response.MockInterview)
            .HasForeignKey(response => response.MockInterviewId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<InterviewQuestion>()
            .HasIndex(question => new { question.Category, question.Topic, question.Difficulty });

        builder.Entity<ResumeDocument>()
            .HasIndex(resume => new { resume.UserId, resume.UploadedAtUtc });
    }
}
