namespace Entities;

public class StudentCompletedCourse
{
    public int CompletionId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public ApplicationUser Student { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public string Grade { get; set; } = string.Empty;
    public DateTime CompletedDate { get; set; }
}