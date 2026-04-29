namespace SchoolSystem.Application.Interfaces;

using SchoolSystem.Core.Entities;

public interface ITenantService
{
    string? GetDatabaseProvider();
    string? GetConnectionString();
    Tenant? GetCurrentTenant();
    void SetTenant(string tenantId);
}
