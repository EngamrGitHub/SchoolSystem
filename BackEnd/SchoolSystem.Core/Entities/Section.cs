using System.Collections.Generic;

namespace SchoolSystem.Core.Entities;

public class Section
{
    public int Id { get; set; }
    public string SectionName { get; set; } = string.Empty;
    public int GradeCount { get; set; } // Capacity

    public int ClassId { get; set; }
    public Class Class { get; set; } = null!;

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<SubjectAssign> SubjectAssignments { get; set; } = new List<SubjectAssign>();
}
