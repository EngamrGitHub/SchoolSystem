namespace SchoolSystem.Core.Entities;

public class HalfYearExam
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int ExamId { get; set; }
    public Exam Exam { get; set; } = null!;

    public int YearId { get; set; }
    public AcademicYear Year { get; set; } = null!;

    public int SectionId { get; set; }
    public Section Section { get; set; } = null!;

    public float Total { get; set; }
    public bool AffectsOverall { get; set; }
}
