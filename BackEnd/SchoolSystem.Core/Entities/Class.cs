using System.Collections.Generic;

namespace SchoolSystem.Core.Entities;

public class Class
{
    public int Id { get; set; }
    public string ClassName { get; set; } = string.Empty;

    public int StageId { get; set; }
    public Stage Stage { get; set; } = null!;

    public ICollection<Section> Sections { get; set; } = new List<Section>();
}
