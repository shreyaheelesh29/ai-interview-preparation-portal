using AIInterviewPreparationPortal.Models;

namespace AIInterviewPreparationPortal.ViewModels;

public class DashboardViewModel
{
    public int MockInterviewCount { get; set; }

    public int ResumeCount { get; set; }

    public int AverageScore { get; set; }

    public int QuestionsAvailable { get; set; }

    public IReadOnlyList<MockInterview> RecentInterviews { get; set; } = Array.Empty<MockInterview>();

    public IReadOnlyList<ResumeDocument> RecentResumes { get; set; } = Array.Empty<ResumeDocument>();

    public IReadOnlyList<int> ScoreTrend { get; set; } = Array.Empty<int>();

    public IReadOnlyList<string> ScoreLabels { get; set; } = Array.Empty<string>();
}
