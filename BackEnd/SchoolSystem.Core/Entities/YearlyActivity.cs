namespace SchoolSystem.Core.Entities;

public class YearlyActivity
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int YearId { get; set; }
    public AcademicYear Year { get; set; } = null!;

    public int SectionId { get; set; }
    public Section Section { get; set; } = null!;

    public float Cooperative { get; set; }
    public float AdminTasks { get; set; }
    public string Behavior { get; set; } = string.Empty;
}
