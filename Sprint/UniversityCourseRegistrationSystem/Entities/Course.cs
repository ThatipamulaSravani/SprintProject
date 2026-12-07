namespace Entities;

public class Course
{
    public int CourseId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Credits { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<CoursePrerequisite> Prerequisites { get; set; } = new List<CoursePrerequisite>();
    public ICollection<CoursePrerequisite> RequiredForCourses { get; set; } = new List<CoursePrerequisite>();
    public ICollection<CourseBatch> CourseBatches { get; set; } = new List<CourseBatch>();
    public ICollection<StudentCompletedCourse> CompletedByStudents { get; set; } = new List<StudentCompletedCourse>();
}