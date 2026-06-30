using AIInterviewPreparationPortal.Data;
using AIInterviewPreparationPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AIInterviewPreparationPortal.Models;

namespace AIInterviewPreparationPortal.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var interviews = await _db.MockInterviews
            .Where(interview => interview.UserId == userId)
            .OrderByDescending(interview => interview.StartedAtUtc)
            .Take(8)
            .ToListAsync();

        var allScores = await _db.MockInterviews
            .Where(interview => interview.UserId == userId && interview.CompletedAtUtc != null)
            .OrderBy(interview => interview.StartedAtUtc)
            .Select(interview => new { interview.Score, interview.StartedAtUtc })
            .ToListAsync();

        var resumes = await _db.ResumeDocuments
            .Where(resume => resume.UserId == userId)
            .OrderByDescending(resume => resume.UploadedAtUtc)
            .Take(4)
            .ToListAsync();

        var model = new DashboardViewModel
        {
            MockInterviewCount = allScores.Count,
            ResumeCount = await _db.ResumeDocuments.CountAsync(resume => resume.UserId == userId),
            AverageScore = allScores.Count == 0 ? 0 : (int)Math.Round(allScores.Average(score => score.Score)),
            QuestionsAvailable = await _db.InterviewQuestions.CountAsync(),
            RecentInterviews = interviews,
            RecentResumes = resumes,
            ScoreTrend = allScores.TakeLast(7).Select(score => score.Score).ToList(),
            ScoreLabels = allScores.TakeLast(7).Select(score => score.StartedAtUtc.ToLocalTime().ToString("MMM d")).ToList()
        };

        return View(model);
    }
}
