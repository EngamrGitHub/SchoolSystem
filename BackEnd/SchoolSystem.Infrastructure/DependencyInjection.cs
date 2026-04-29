using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchoolSystem.Application.Interfaces;
using SchoolSystem.Core.Interfaces;
using SchoolSystem.Infrastructure.Data;
using SchoolSystem.Infrastructure.Repositories;
using SchoolSystem.Infrastructure.Services;

namespace SchoolSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>();

        // Register Repositories
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        // Register Services
        services.AddScoped<ITenantService, TenantService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
