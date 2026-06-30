using System.ComponentModel.DataAnnotations;

namespace AIInterviewPreparationPortal.Models;

public class InterviewResponse
{
    public int Id { get; set; }

    public int MockInterviewId { get; set; }

    public MockInterview? MockInterview { get; set; }

    public int InterviewQuestionId { get; set; }

    public InterviewQuestion? InterviewQuestion { get; set; }

    [Required]
    public string Answer { get; set; } = string.Empty;

    public int Score { get; set; }

    public string? Feedback { get; set; }
}
