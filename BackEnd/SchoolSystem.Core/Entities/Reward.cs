using System;

namespace SchoolSystem.Core.Entities;

public class Reward
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int YearId { get; set; }
    public AcademicYear Year { get; set; } = null!;

    public string RewardType { get; set; } = string.Empty;
    public float Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
}
