namespace SchoolSystem.API.Middleware;

using Microsoft.AspNetCore.Http;
using SchoolSystem.Application.Interfaces;
using System.Linq;
using System.Threading.Tasks;
using System;

public class TenantResolverMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolverMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
    {
        var tenantId = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();
        
        if (!string.IsNullOrEmpty(tenantId))
        {
            try
            {
                tenantService.SetTenant(tenantId);
            }
            catch(Exception)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid Tenant ID");
                return;
            }
        }
        
        await _next(context);
    }
}
