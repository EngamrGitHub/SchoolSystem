namespace SchoolSystem.Application.DTOs;

public class SubjectDto
{
    public int Id { get; set; }
    public string SubjectName { get; set; } = string.Empty;
}

public class CreateSubjectDto
{
    public string SubjectName { get; set; } = string.Empty;
}
