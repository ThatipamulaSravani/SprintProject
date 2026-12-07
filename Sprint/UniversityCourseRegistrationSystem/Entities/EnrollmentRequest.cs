using Constants;

namespace Entities;

public class EnrollmentRequest
{
    public int EnrollmentId { get; set; }
    public string SubmissionIdentifier { get; set; } = Guid.NewGuid().ToString("N");

    public string StudentId { get; set; } = string.Empty;
    public ApplicationUser Student { get; set; } = null!;

    public int BatchId { get; set; }
    public CourseBatch Batch { get; set; } = null!;

    public string Status { get; set; } = EnrollmentStatuses.Draft;
    public string? DecisionReason { get; set; }
    public string? JsonBlobUrl { get; set; }
    public string? EvidenceBlobUrl { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }

    public string? ReviewedByAdminId { get; set; }
    public ApplicationUser? ReviewedByAdmin { get; set; }

    public ICollection<EnrollmentHistoryLog> HistoryLogs { get; set; } = new List<EnrollmentHistoryLog>();
    public ICollection<NotificationLog> NotificationLogs { get; set; } = new List<NotificationLog>();
}