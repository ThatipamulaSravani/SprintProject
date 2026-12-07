namespace Entities;

public class AcademicTerm
{
    public int TermId { get; set; }
    public string TermName { get; set; } = string.Empty;
    public DateTime RegistrationStartDate { get; set; }
    public DateTime RegistrationEndDate { get; set; }
    public DateTime WithdrawalDeadline { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<CourseBatch> CourseBatches { get; set; } = new List<CourseBatch>();
}