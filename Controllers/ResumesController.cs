using AIInterviewPreparationPortal.Data;
using AIInterviewPreparationPortal.Models;
using AIInterviewPreparationPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AIInterviewPreparationPortal.Controllers;

[Authorize]
public class ResumesController : Controller
{
    private static readonly string[] AllowedExtensions = [".pdf", ".doc", ".docx"];
    private readonly AiFeedbackService _feedbackService;
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _environment;
    private readonly UserManager<ApplicationUser> _userManager;

    public ResumesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, IWebHostEnvironment environment, AiFeedbackService feedbackService)
    {
        _db = db;
        _userManager = userManager;
        _environment = environment;
        _feedbackService = feedbackService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var resumes = await _db.ResumeDocuments
            .Where(resume => resume.UserId == userId)
            .OrderByDescending(resume => resume.UploadedAtUtc)
            .ToListAsync();

        return View(resumes);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(IFormFile resume)
    {
        if (resume == null || resume.Length == 0)
        {
            TempData["Error"] = "Choose a resume file before uploading.";
            return RedirectToAction(nameof(Index));
        }

        if (resume.Length > 4_000_000)
        {
            TempData["Error"] = "Resume must be under 4 MB.";
            return RedirectToAction(nameof(Index));
        }

        var extension = Path.GetExtension(resume.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            TempData["Error"] = "Upload a PDF, DOC, or DOCX resume.";
            return RedirectToAction(nameof(Index));
        }

        var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsPath);
        var storedFileName = $"{Guid.NewGuid():N}{extension}";
        var storedPath = Path.Combine(uploadsPath, storedFileName);

        await using (var stream = System.IO.File.Create(storedPath))
        {
            await resume.CopyToAsync(stream);
        }

        var analysis = _feedbackService.AnalyzeResume(resume);
        _db.ResumeDocuments.Add(new ResumeDocument
        {
            UserId = _userManager.GetUserId(User)!,
            OriginalFileName = Path.GetFileName(resume.FileName),
            StoredFileName = storedFileName,
            ContentType = resume.ContentType,
            SizeBytes = resume.Length,
            AtsScore = analysis.Score,
            AnalysisSummary = analysis.Summary
        });

        await _db.SaveChangesAsync();
        TempData["Success"] = "Resume uploaded and analyzed.";

        return RedirectToAction(nameof(Index));
    }
}
