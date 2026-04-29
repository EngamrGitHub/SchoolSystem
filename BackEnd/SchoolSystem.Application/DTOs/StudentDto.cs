using System;

namespace SchoolSystem.Application.DTOs;

public class StudentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string Religion { get; set; } = string.Empty;
    public string ParentName { get; set; } = string.Empty;
    public decimal Discount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
}

public class CreateStudentDto
{
    public string Name { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string Religion { get; set; } = string.Empty;
    public decimal Discount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public int? SectionId { get; set; }
}
