using System.ComponentModel.DataAnnotations;
using AIInterviewPreparationPortal.Models;

namespace AIInterviewPreparationPortal.ViewModels;

public class StartInterviewViewModel
{
    [Required, StringLength(140)]
    public string Role { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string InterviewType { get; set; } = "Mixed";

    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Intermediate;
}

public class InterviewQuestionAnswerViewModel
{
    public int QuestionId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Prompt { get; set; } = string.Empty;

    public string Topic { get; set; } = string.Empty;

    public QuestionCategory Category { get; set; }

    [Required]
    public string Answer { get; set; } = string.Empty;
}

public class TakeInterviewViewModel
{
    public int InterviewId { get; set; }

    public string Role { get; set; } = string.Empty;

    public List<InterviewQuestionAnswerViewModel> Questions { get; set; } = new();
}
