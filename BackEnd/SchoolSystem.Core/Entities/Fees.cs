using System;

namespace SchoolSystem.Core.Entities;

public class Fees
{
    public int Id { get; set; }

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public int YearId { get; set; }
    public AcademicYear Year { get; set; } = null!;

    public float Amount { get; set; }
    public DateTime PaidDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty; // Cash, Card, Bank Transfer
}
