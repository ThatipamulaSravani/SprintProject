using Microsoft.AspNetCore.Identity;

namespace Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? StudentRollNumber { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<StudentCompletedCourse> CompletedCourses { get; set; } = new List<StudentCompletedCourse>();
    public ICollection<EnrollmentRequest> EnrollmentRequests { get; set; } = new List<EnrollmentRequest>();
    public ICollection<EnrollmentRequest> ReviewedRequests { get; set; } = new List<EnrollmentRequest>();
    public ICollection<EnrollmentHistoryLog> ChangedHistoryLogs { get; set; } = new List<EnrollmentHistoryLog>();
}