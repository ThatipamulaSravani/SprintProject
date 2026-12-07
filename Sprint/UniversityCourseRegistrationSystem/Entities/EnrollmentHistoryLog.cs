namespace Entities;

public class EnrollmentHistoryLog
{
    public int HistoryId { get; set; }
    public int EnrollmentId { get; set; }
    public EnrollmentRequest Enrollment { get; set; } = null!;

    public string? PreviousStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;

    public string ChangedByUserId { get; set; } = string.Empty;
    public ApplicationUser ChangedByUser { get; set; } = null!;

    public string? Remarks { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}