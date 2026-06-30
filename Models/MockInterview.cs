using System.ComponentModel.DataAnnotations;

namespace AIInterviewPreparationPortal.Models;

public class MockInterview
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    [Required, StringLength(140)]
    public string Role { get; set; } = string.Empty;

    [StringLength(80)]
    public string InterviewType { get; set; } = "Mixed";

    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAtUtc { get; set; }

    public int Score { get; set; }

    public string? SummaryFeedback { get; set; }

    public List<InterviewResponse> Responses { get; set; } = new();
}
