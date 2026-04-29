using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Application.Interfaces;
using SchoolSystem.Core.Entities;
using System.Threading.Tasks;

namespace SchoolSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class YearlyActivityController : ControllerBase
{
    private readonly SchoolSystem.Infrastructure.Data.ApplicationDbContext _context;

    public YearlyActivityController(SchoolSystem.Infrastructure.Data.ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create(SchoolSystem.Application.DTOs.CreateYearlyActivityDto dto)
    {
        try
        {
            if (dto.StudentId == 0 || dto.YearId == 0 || dto.SectionId == 0)
            {
                return BadRequest("يجب اختيار الطالب والعام الدراسي والفصل");
            }

            var activity = new YearlyActivity
            {
                StudentId = dto.StudentId,
                YearId = dto.YearId,
                SectionId = dto.SectionId,
                Cooperative = dto.Cooperative,
                AdminTasks = dto.AdminTasks,
                Behavior = dto.Behavior
            };

            _context.YearlyActivities.Add(activity);
            await _context.SaveChangesAsync();
            return Ok(activity);
        }
        catch (System.Exception ex)
        {
            return BadRequest($"خطأ في الحفظ: {ex.Message}");
        }
    }
}
