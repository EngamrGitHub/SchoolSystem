namespace SchoolSystem.Core.Entities;

public class Grade
{
    public int Id { get; set; }
    
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    public int ExamId { get; set; }
    public Exam Exam { get; set; } = null!;

    public float WrittenScore { get; set; }
    public float PracticalScore { get; set; }
    public float TotalScore { get; set; }
    public bool AffectsFailure { get; set; }
}
