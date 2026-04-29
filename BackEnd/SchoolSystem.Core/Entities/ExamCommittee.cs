using System.Collections.Generic;

namespace SchoolSystem.Core.Entities;

public class ExamCommittee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public int Capacity { get; set; }
    
    public int? SupervisorId { get; set; }
    public Teacher? Supervisor { get; set; }

    public int? Supervisor2Id { get; set; }
    public Teacher? Supervisor2 { get; set; }

    public ICollection<SeatNumber> SeatNumbers { get; set; } = new List<SeatNumber>();
}
