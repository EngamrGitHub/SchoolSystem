namespace SchoolSystem.Application.DTOs;

public class CreateYearlyActivityDto
{
    public int StudentId { get; set; }
    public int YearId { get; set; }
    public int SectionId { get; set; }
    public float Cooperative { get; set; }
    public float AdminTasks { get; set; }
    public string Behavior { get; set; } = string.Empty;
}
