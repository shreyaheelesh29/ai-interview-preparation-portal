using AIInterviewPreparationPortal.Data;
using AIInterviewPreparationPortal.Models;
using AIInterviewPreparationPortal.Services;
using AIInterviewPreparationPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIInterviewPreparationPortal.Controllers;

[Authorize]
public class MockInterviewsController : Controller
{
    private readonly AiFeedbackService _feedbackService;
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public MockInterviewsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, AiFeedbackService feedbackService)
    {
        _db = db;
        _userManager = userManager;
        _feedbackService = feedbackService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var interviews = await _db.MockInterviews
            .Where(interview => interview.UserId == userId)
            .OrderByDescending(interview => interview.StartedAtUtc)
            .ToListAsync();

        return View(interviews);
    }

    [HttpGet]
    public IActionResult Start()
    {
        return View(new StartInterviewViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Start(StartInterviewViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var interview = new MockInterview
        {
            UserId = _userManager.GetUserId(User)!,
            Role = model.Role,
            InterviewType = model.InterviewType
        };

        _db.MockInterviews.Add(interview);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Take), new { id = interview.Id, difficulty = model.Difficulty });
    }

    [HttpGet]
    public async Task<IActionResult> Take(int id, DifficultyLevel difficulty)
    {
        var userId = _userManager.GetUserId(User)!;
        var interview = await _db.MockInterviews.FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId);
        if (interview == null)
        {
            return NotFound();
        }

        var categories = interview.InterviewType switch
        {
            "Coding" => new[] { QuestionCategory.Coding },
            "HR" => new[] { QuestionCategory.HumanResources },
            _ => new[] { QuestionCategory.Coding, QuestionCategory.HumanResources }
        };

        var availableQuestions = await _db.InterviewQuestions
            .Where(question => categories.Contains(question.Category) && question.Difficulty <= difficulty)
            .ToListAsync();

        var questions = availableQuestions
            .OrderBy(_ => Random.Shared.Next())
            .Take(4)
            .Select(question => new InterviewQuestionAnswerViewModel
            {
                QuestionId = question.Id,
                Title = question.Title,
                Prompt = question.Prompt,
                Topic = question.Topic,
                Category = question.Category
            })
            .ToList();

        return View(new TakeInterviewViewModel
        {
            InterviewId = interview.Id,
            Role = interview.Role,
            Questions = questions
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(TakeInterviewViewModel model)
    {
        var userId = _userManager.GetUserId(User)!;
        var interview = await _db.MockInterviews.FirstOrDefaultAsync(item => item.Id == model.InterviewId && item.UserId == userId);
        if (interview == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View("Take", model);
        }

        var questionIds = model.Questions.Select(question => question.QuestionId).ToList();
        var questions = await _db.InterviewQuestions
            .Where(question => questionIds.Contains(question.Id))
            .ToDictionaryAsync(question => question.Id);

        var responses = new List<InterviewResponse>();
        foreach (var answer in model.Questions)
        {
            var question = questions[answer.QuestionId];
            var feedback = _feedbackService.EvaluateAnswer(question, answer.Answer);
            responses.Add(new InterviewResponse
            {
                MockInterviewId = interview.Id,
                InterviewQuestionId = question.Id,
                Answer = answer.Answer,
                Score = feedback.Score,
                Feedback = feedback.Feedback
            });
        }

        interview.CompletedAtUtc = DateTime.UtcNow;
        interview.Score = (int)Math.Round(responses.Average(response => response.Score));
        interview.SummaryFeedback = BuildSummary(interview.Score);

        _db.InterviewResponses.AddRange(responses);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = interview.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = _userManager.GetUserId(User)!;
        var interview = await _db.MockInterviews
            .Include(item => item.Responses)
            .ThenInclude(response => response.InterviewQuestion)
            .FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId);

        return interview == null ? NotFound() : View(interview);
    }

    private static string BuildSummary(int score)
    {
        return score switch
        {
            >= 85 => "Excellent performance. Keep polishing concise storytelling and role-specific examples.",
            >= 70 => "Strong base. Add more measurable impact and explicit tradeoff discussion.",
            >= 50 => "Promising, but your answers need clearer structure and deeper reasoning.",
            _ => "Focus on fundamentals: answer the question directly, then add context, action, and result."
        };
    }
}
