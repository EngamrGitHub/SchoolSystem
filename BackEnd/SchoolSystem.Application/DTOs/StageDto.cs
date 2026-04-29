namespace SchoolSystem.Application.DTOs;

public class StageDto
{
    public int Id { get; set; }
    public string StageName { get; set; } = string.Empty;
}

public class CreateStageDto
{
    public string StageName { get; set; } = string.Empty;
}
