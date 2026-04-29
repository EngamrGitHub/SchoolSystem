using System;
using System.Collections.Generic;

namespace SchoolSystem.Core.Entities;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // FullName in ERD
    public string NationalId { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string Religion { get; set; } = string.Empty; // Muslim, Christian
    public decimal Discount { get; set; } // Percentage or fixed amount
    public string PaymentMethod { get; set; } = string.Empty; // Default payment method
    
    public int? ParentId { get; set; }
    public Parent? Parent { get; set; }

    public ICollection<StudentSubject> StudentSubjects { get; set; } = new List<StudentSubject>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public ICollection<YearlyGrade> YearlyGrades { get; set; } = new List<YearlyGrade>();
    public ICollection<HalfYearExam> HalfYearExams { get; set; } = new List<HalfYearExam>();
    public ICollection<GradeEdit> GradeEdits { get; set; } = new List<GradeEdit>();
    public ICollection<YearlyActivity> YearlyActivities { get; set; } = new List<YearlyActivity>();
    public ICollection<Fees> Fees { get; set; } = new List<Fees>();
    public ICollection<Reward> Rewards { get; set; } = new List<Reward>();
}
