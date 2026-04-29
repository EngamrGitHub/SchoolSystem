namespace SchoolSystem.Infrastructure.Services;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using SchoolSystem.Application.Interfaces;
using SchoolSystem.Core.Entities;
using System.Linq;
using System;

public class TenantService : ITenantService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IConfiguration _configuration;
    private Tenant? _currentTenant;

    public TenantService(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
    {
        _httpContextAccessor = httpContextAccessor;
        _configuration = configuration;
        
        var tenantId = _httpContextAccessor.HttpContext?.Request.Headers["X-Tenant-Id"].FirstOrDefault();
        if (!string.IsNullOrEmpty(tenantId))
        {
            SetTenant(tenantId);
        }
    }

    public string? GetConnectionString()
    {
        return _currentTenant?.ConnectionString;
    }

    public Tenant? GetCurrentTenant()
    {
        return _currentTenant;
    }

    public string? GetDatabaseProvider()
    {
        return "sqlserver";
    }

    public void SetTenant(string tenantId)
    {
        var connectionString = _configuration.GetConnectionString($"Tenant_{tenantId}");
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new Exception("Invalid tenant.");
        }
        
        _currentTenant = new Tenant 
        { 
            Id = tenantId, 
            Name = tenantId, 
            ConnectionString = connectionString 
        };
    }
}
