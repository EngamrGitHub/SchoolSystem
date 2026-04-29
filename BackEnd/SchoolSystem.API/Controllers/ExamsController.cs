using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Core.Entities;
using SchoolSystem.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ExamsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ExamsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _context.Exams.ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(Exam exam)
    {
        _context.Exams.Add(exam);
        await _context.SaveChangesAsync();
        return Ok(exam);
    }
}
