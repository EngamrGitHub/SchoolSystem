using Microsoft.Extensions.DependencyInjection;
using SchoolSystem.Application.Interfaces;
using SchoolSystem.Application.Services;
using System.Reflection;

namespace SchoolSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register Services
        services.AddScoped(typeof(IGenericService<>), typeof(GenericService<>));
        services.AddScoped<IPdfReportService, PdfReportService>();

        // Register AutoMapper
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        return services;
    }
}
