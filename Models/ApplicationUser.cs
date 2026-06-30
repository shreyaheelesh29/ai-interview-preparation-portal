using Microsoft.AspNetCore.Identity;

namespace AIInterviewPreparationPortal.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
    public string? TargetRole { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
