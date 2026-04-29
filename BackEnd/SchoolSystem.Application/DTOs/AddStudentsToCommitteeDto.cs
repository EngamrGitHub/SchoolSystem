using System.Collections.Generic;

namespace SchoolSystem.Application.DTOs;

public class AddStudentToCommitteeDto
{
    public int StudentId { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
}

public class AddStudentsToCommitteeRequest
{
    public List<AddStudentToCommitteeDto> Students { get; set; } = new();
}
