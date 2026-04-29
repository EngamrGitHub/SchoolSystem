namespace SchoolSystem.Core.Entities;

public class SeatNumber
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public string Number { get; set; } = string.Empty; // رقم الجلوس
    
    public int? CommitteeId { get; set; }
    public ExamCommittee? Committee { get; set; }
}
