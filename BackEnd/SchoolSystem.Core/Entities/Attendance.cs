using System;

namespace SchoolSystem.Core.Entities;

public class Attendance
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    public int YearId { get; set; }
    public AcademicYear Year { get; set; } = null!;

    public int SectionId { get; set; }
    public Section Section { get; set; } = null!;

    public DateTime AttendDate { get; set; }
    public string Status { get; set; } = string.Empty; // Present, Absent, Late
    public string AbsenceType { get; set; } = string.Empty; // Excused, Unexcused
}
