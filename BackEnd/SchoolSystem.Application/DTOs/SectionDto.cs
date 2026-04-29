namespace SchoolSystem.Application.DTOs;

public class SectionDto
{
    public int Id { get; set; }
    public string SectionName { get; set; } = string.Empty;
    public int GradeCount { get; set; }
    public int ClassId { get; set; }
}

public class CreateSectionDto
{
    public string SectionName { get; set; } = string.Empty;
    public int GradeCount { get; set; }
    public int ClassId { get; set; }
}
