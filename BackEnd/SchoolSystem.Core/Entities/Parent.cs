using System.Collections.Generic;

namespace SchoolSystem.Core.Entities;

public class Parent
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Job { get; set; } = string.Empty;
    public string NationalId { get; set; } = string.Empty;

    public ICollection<Student> Students { get; set; } = new List<Student>();
}
