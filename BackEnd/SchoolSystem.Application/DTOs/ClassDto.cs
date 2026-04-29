namespace SchoolSystem.Application.DTOs;

public class ClassDto
{
    public int Id { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
}

public class CreateClassDto
{
    public string ClassName { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public int StageId { get; set; }
}
