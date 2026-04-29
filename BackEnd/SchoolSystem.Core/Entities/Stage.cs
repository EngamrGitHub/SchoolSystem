using System.Collections.Generic;

namespace SchoolSystem.Core.Entities;

public class Stage
{
    public int Id { get; set; }
    public string StageName { get; set; } = string.Empty; // Primary, Preparatory, Secondary

    public ICollection<Class> Classes { get; set; } = new List<Class>();
    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
