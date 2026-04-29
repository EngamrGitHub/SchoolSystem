using System;

namespace SchoolSystem.Core.Entities;

public class Enrollment
{
    public int Id { get; set; }
    
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int YearId { get; set; }
    public AcademicYear Year { get; set; } = null!;

    public int SectionId { get; set; }
    public Section Section { get; set; } = null!;

    public DateTime EnrollDate { get; set; }
    public string Status { get; set; } = string.Empty; // Active, Suspended, Graduated
}
