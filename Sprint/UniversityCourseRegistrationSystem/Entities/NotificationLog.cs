namespace Entities;

public class NotificationLog
{
    public int NotificationId { get; set; }
    public int EnrollmentId { get; set; }
    public EnrollmentRequest Enrollment { get; set; } = null!;

    public string RecipientEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string DeliveryStatus { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}