using System.ComponentModel.DataAnnotations;

namespace Entities;

public class CourseBatch
{
    public int BatchId { get; set; }
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public int TermId { get; set; }
    public AcademicTerm Term { get; set; } = null!;

    public string BatchCode { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public int MaxCapacity { get; set; }
    public int EnrolledCount { get; set; }
    public bool RequiresManualApproval { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public ICollection<BatchSchedule> Schedules { get; set; } = new List<BatchSchedule>();
    public ICollection<EnrollmentRequest> EnrollmentRequests { get; set; } = new List<EnrollmentRequest>();
}