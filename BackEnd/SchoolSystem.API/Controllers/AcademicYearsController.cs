using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Infrastructure.Data;
using SchoolSystem.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AcademicYearsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AcademicYearsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var years = await _context.AcademicYears.ToListAsync();
        return Ok(years);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var year = await _context.AcademicYears.FindAsync(id);
        if (year == null) return NotFound();
        return Ok(year);
    }

    [HttpPost]
    public async Task<IActionResult> Create(AcademicYear year)
    {
        _context.AcademicYears.Add(year);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = year.Id }, year);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, AcademicYear year)
    {
        if (id != year.Id) return BadRequest();
        _context.Entry(year).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var year = await _context.AcademicYears.FindAsync(id);
        if (year == null) return NotFound();
        _context.AcademicYears.Remove(year);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
