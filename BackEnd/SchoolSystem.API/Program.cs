using Microsoft.EntityFrameworkCore;
using SchoolSystem.Core.Entities;
using SchoolSystem.Infrastructure.Data;
using SchoolSystem.Application;
using SchoolSystem.Infrastructure;
using SchoolSystem.Application.Interfaces;
using SchoolSystem.Infrastructure.Services;
using SchoolSystem.API.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using SchoolSystem.Core.Interfaces;
using SchoolSystem.Infrastructure.Repositories;
using SchoolSystem.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options => {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add layer dependencies
builder.Services.AddHttpContextAccessor();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "superSecretKey@345"))
        };
    });

// Enable CORS for Angular frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseMiddleware<TenantResolverMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    var authService = services.GetRequiredService<IAuthService>();
    
    // Seed initial data
    if (!context.AcademicYears.Any())
    {
        context.AcademicYears.Add(new AcademicYear { YearLabel = "2023/2024", StartDate = DateTime.Now, EndDate = DateTime.Now.AddYears(1) });
    }

    if (!context.Stages.Any())
    {
        var stage = new Stage { StageName = "المرحلة الابتدائية" };
        context.Stages.Add(stage);
        await context.SaveChangesAsync();

        var cls = new Class { ClassName = "الصف الأول", StageId = stage.Id };
        context.Classes.Add(cls);
        await context.SaveChangesAsync();

        var sec = new Section { SectionName = "فصل 1/أ", ClassId = cls.Id, GradeCount = 30 };
        context.Sections.Add(sec);
        await context.SaveChangesAsync();

        if (!context.Exams.Any())
        {
            context.Exams.Add(new Exam 
            { 
                ExamName = "امتحان نهاية العام", 
                ExamType = "Final", 
                ExamDate = DateTime.Now,
                YearId = context.AcademicYears.First().Id,
                SectionId = sec.Id
            });
        }
    }
    
    await context.SaveChangesAsync();
    
    if (!context.Users.Any())
    {
        await authService.RegisterAsync("admin", "password123", "Admin");
    }
}

app.Run();
