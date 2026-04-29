using System;
using System.Collections.Generic;

namespace SchoolSystem.Core.Entities;

public class AcademicYear
{
    public int Id { get; set; }
    public string YearLabel { get; set; } = string.Empty; // e.g., 2023/2024
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<SubjectAssign> SubjectAssignments { get; set; } = new List<SubjectAssign>();
    public ICollection<Exam> Exams { get; set; } = new List<Exam>();
}
