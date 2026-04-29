using System;
using System.Collections.Generic;

namespace SchoolSystem.Core.Entities;

public class Exam
{
    public int Id { get; set; }
    public string ExamName { get; set; } = string.Empty;
    public string ExamType { get; set; } = string.Empty; // Monthly, Final
    public DateTime ExamDate { get; set; }

    public int YearId { get; set; }
    public AcademicYear Year { get; set; } = null!;

    public int SectionId { get; set; }
    public Section Section { get; set; } = null!;

    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    public ICollection<HalfYearExam> HalfYearExams { get; set; } = new List<HalfYearExam>();
    public ICollection<GradeEdit> GradeEdits { get; set; } = new List<GradeEdit>();
}
