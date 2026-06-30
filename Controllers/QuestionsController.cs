using AIInterviewPreparationPortal.Data;
using AIInterviewPreparationPortal.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIInterviewPreparationPortal.Controllers;

[Authorize]
public class QuestionsController : Controller
{
    private readonly ApplicationDbContext _db;

    public QuestionsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(QuestionCategory? category, DifficultyLevel? difficulty)
    {
        var query = _db.InterviewQuestions.AsQueryable();

        if (category.HasValue)
        {
            query = query.Where(question => question.Category == category.Value);
        }

        if (difficulty.HasValue)
        {
            query = query.Where(question => question.Difficulty == difficulty.Value);
        }

        ViewBag.Category = category;
        ViewBag.Difficulty = difficulty;

        var questions = await query
            .OrderBy(question => question.Category)
            .ThenBy(question => question.Difficulty)
            .ThenBy(question => question.Topic)
            .ToListAsync();

        return View(questions);
    }
}
