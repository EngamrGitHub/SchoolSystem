using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Application.DTOs;
using SchoolSystem.Infrastructure.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StagesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public StagesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var stages = await _context.Stages
            .Select(s => new {
                s.Id,
                s.StageName,
                StudentCount = s.Classes.SelectMany(c => c.Sections).SelectMany(sec => sec.Enrollments).Count(),
                ClassCount = s.Classes.Count,
                SubjectCount = s.Subjects.Count
            })
            .ToListAsync();

        return Ok(stages);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var stage = await _context.Stages.FindAsync(id);
        if (stage == null) return NotFound();
        return Ok(stage);
    }

    [HttpGet("{id}/details")]
    public async Task<IActionResult> GetStageDetails(int id)
    {
        var stage = await _context.Stages
            .Include(s => s.Classes)
                .ThenInclude(c => c.Sections)
                    .ThenInclude(sec => sec.Enrollments)
                        .ThenInclude(e => e.Student)
                            .ThenInclude(st => st.Grades)
                                .ThenInclude(g => g.Subject)
            .Include(s => s.Subjects)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (stage == null) return NotFound();

        var students = stage.Classes
            .SelectMany(c => c.Sections)
            .SelectMany(sec => sec.Enrollments)
            .Select(e => e.Student)
            .Where(s => s != null)
            .Distinct()
            .Select(s => new
            {
                s.Id,
                s.Name,
                ClassName = stage.Classes
                    .SelectMany(c => c.Sections)
                    .Where(sec => sec.Enrollments.Any(e => e.StudentId == s.Id))
                    .Select(sec => sec.Class?.ClassName ?? "")
                    .FirstOrDefault() ?? "N/A",
                SectionName = stage.Classes
                    .SelectMany(c => c.Sections)
                    .Where(sec => sec.Enrollments.Any(e => e.StudentId == s.Id))
                    .Select(sec => sec.SectionName)
                    .FirstOrDefault() ?? "N/A",
                Grades = s.Grades
                    .Where(g => stage.Subjects.Any(sub => sub.Id == g.SubjectId))
                    .Select(g => new
                    {
                        SubjectName = g.Subject?.SubjectName ?? "N/A",
                        g.WrittenScore,
                        g.PracticalScore,
                        g.TotalScore,
                        Status = g.TotalScore >= 50 ? "ناجح" : "راسب"
                    }).ToList(),
                Average = s.Grades
                    .Where(g => stage.Subjects.Any(sub => sub.Id == g.SubjectId))
                    .Any() 
                    ? Math.Round(s.Grades
                        .Where(g => stage.Subjects.Any(sub => sub.Id == g.SubjectId))
                        .Average(g => g.TotalScore), 2)
                    : 0
            }).ToList();

        var result = new
        {
            stage.Id,
            stage.StageName,
            Subjects = stage.Subjects.Select(sub => new { sub.Id, sub.SubjectName }).ToList(),
            Classes = stage.Classes.Select(c => new
            {
                c.Id,
                c.ClassName,
                Sections = c.Sections.Select(sec => new { sec.Id, sec.SectionName }).ToList()
            }).ToList(),
            Students = students,
            TotalStudents = students.Count,
            PassCount = students.Count(s => s.Average >= 50),
            FailCount = students.Count(s => s.Average < 50 && s.Grades.Any()),
            OverallAverage = students.Any(s => s.Grades.Any()) 
                ? Math.Round(students.Where(s => s.Grades.Any()).Average(s => s.Average), 2) 
                : 0
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateStageDto dto)
    {
        var stage = new SchoolSystem.Core.Entities.Stage { StageName = dto.StageName };
        _context.Stages.Add(stage);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = stage.Id }, stage);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateStageDto dto)
    {
        var stage = await _context.Stages.FindAsync(id);
        if (stage == null) return NotFound();
        stage.StageName = dto.StageName;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var stage = await _context.Stages.FindAsync(id);
        if (stage == null) return NotFound();
        _context.Stages.Remove(stage);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
