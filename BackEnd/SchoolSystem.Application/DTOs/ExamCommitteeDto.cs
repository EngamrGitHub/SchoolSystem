namespace SchoolSystem.Application.DTOs;

public class ExamCommitteeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string SupervisorName { get; set; } = string.Empty;
    public int? SupervisorId { get; set; }
    public string Supervisor2Name { get; set; } = string.Empty;
    public int? Supervisor2Id { get; set; }
    
    public int StudentCount { get; set; }
    public int MuslimCount { get; set; }
    public int ChristianCount { get; set; }
    public string SeatNumberRange { get; set; } = string.Empty;
}

public class CreateExamCommitteeDto
{
    public string Name { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int? SupervisorId { get; set; }
    public int? Supervisor2Id { get; set; }
}
