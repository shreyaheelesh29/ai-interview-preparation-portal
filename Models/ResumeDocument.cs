using System.ComponentModel.DataAnnotations;

namespace AIInterviewPreparationPortal.Models;

public class ResumeDocument
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    [Required, StringLength(260)]
    public string OriginalFileName { get; set; } = string.Empty;

    [Required, StringLength(260)]
    public string StoredFileName { get; set; } = string.Empty;

    [StringLength(80)]
    public string ContentType { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;

    public string? AnalysisSummary { get; set; }

    public int AtsScore { get; set; }
}
