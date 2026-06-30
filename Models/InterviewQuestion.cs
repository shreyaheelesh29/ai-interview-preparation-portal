using System.ComponentModel.DataAnnotations;

namespace AIInterviewPreparationPortal.Models;

public class InterviewQuestion
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Prompt { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Topic { get; set; } = string.Empty;

    public QuestionCategory Category { get; set; }

    public DifficultyLevel Difficulty { get; set; }

    public string? SampleAnswer { get; set; }

    public string? StarterCode { get; set; }
}
