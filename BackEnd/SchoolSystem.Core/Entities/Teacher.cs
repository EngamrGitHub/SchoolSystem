using System;
using System.Collections.Generic;

namespace SchoolSystem.Core.Entities;

public class Teacher
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public string Degree { get; set; } = string.Empty;

    public ICollection<SubjectAssign> SubjectAssignments { get; set; } = new List<SubjectAssign>();
}
