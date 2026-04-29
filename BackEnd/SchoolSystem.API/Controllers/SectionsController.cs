using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Application.DTOs;
using SchoolSystem.Infrastructure.Data;
using SchoolSystem.Core.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SectionsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public SectionsController(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var sections = await _context.Sections
            .Include(s => s.Class)
            .ToListAsync();
        return Ok(sections);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var section = await _context.Sections
            .Include(s => s.Class)
            .FirstOrDefaultAsync(s => s.Id == id);
            
        if (section == null) return NotFound();
        return Ok(section);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSectionDto dto)
    {
        var section = new Section 
        { 
            SectionName = dto.SectionName,
            GradeCount = dto.GradeCount,
            ClassId = dto.ClassId
        };
        _context.Sections.Add(section);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = section.Id }, section);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateSectionDto dto)
    {
        var section = await _context.Sections.FindAsync(id);
        if (section == null) return NotFound();
        
        section.SectionName = dto.SectionName;
        section.GradeCount = dto.GradeCount;
        section.ClassId = dto.ClassId;
        
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var section = await _context.Sections.FindAsync(id);
        if (section == null) return NotFound();
        _context.Sections.Remove(section);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
