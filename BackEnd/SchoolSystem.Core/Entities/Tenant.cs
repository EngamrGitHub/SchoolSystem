namespace SchoolSystem.Core.Entities;

public class Tenant
{
    public string Id { get; set; } = string.Empty; // e.g., "School1"
    public string Name { get; set; } = string.Empty; // e.g., "مدرسة الجيزة الخاصة"
    public string ConnectionString { get; set; } = string.Empty; // Connection string to this school's DB
}
