namespace SchoolSystem.Core.Entities;

public class GradeEdit
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    public int ExamId { get; set; }
    public Exam Exam { get; set; } = null!;

    public float OldScore { get; set; }
    public float NewScore { get; set; }
    public string Reason { get; set; } = string.Empty;
}
