using System.Collections.Generic;

namespace SchoolSystem.Core.Entities;

public class Subject
{
    public int Id { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public int WeeklyHours { get; set; }
    public bool IsActive { get; set; }

    public int StageId { get; set; }
    public Stage Stage { get; set; } = null!;

    public ICollection<StudentSubject> StudentSubjects { get; set; } = new List<StudentSubject>();
    public ICollection<SubjectAssign> SubjectAssignments { get; set; } = new List<SubjectAssign>();
    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
