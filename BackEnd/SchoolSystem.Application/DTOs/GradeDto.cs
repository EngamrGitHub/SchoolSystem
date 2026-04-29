namespace SchoolSystem.Application.DTOs;

public class GradeDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public int ExamId { get; set; }
    public float WrittenScore { get; set; }
    public float PracticalScore { get; set; }
    public float TotalScore { get; set; }
    public bool AffectsFailure { get; set; }
    public string Status { get; set; } = string.Empty; // ناجح / راسب
}

public class CreateGradeDto
{
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public int ExamId { get; set; }
    public float WrittenScore { get; set; }
    public float PracticalScore { get; set; }
    public bool AffectsFailure { get; set; }
}
