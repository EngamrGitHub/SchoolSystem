using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Application.DTOs;
using SchoolSystem.Application.Interfaces;
using SchoolSystem.Core.Entities;
using SchoolSystem.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GradesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public GradesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var grades = await _context.Grades
            .Include(g => g.Student)
            .Include(g => g.Subject)
            .ToListAsync();

        var dtos = grades.Select(g => new GradeDto
        {
            Id = g.Id,
            StudentId = g.StudentId,
            StudentName = g.Student?.Name ?? "N/A",
            SubjectId = g.SubjectId,
            SubjectName = g.Subject?.SubjectName ?? "N/A",
            ExamId = g.ExamId,
            WrittenScore = g.WrittenScore,
            PracticalScore = g.PracticalScore,
            TotalScore = g.TotalScore,
            AffectsFailure = g.AffectsFailure,
            Status = g.TotalScore >= 50 ? "ناجح" : "راسب"
        });

        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var g = await _context.Grades
            .Include(g => g.Student)
            .Include(g => g.Subject)
            .FirstOrDefaultAsync(g => g.Id == id);
        if (g == null) return NotFound();

        return Ok(new GradeDto
        {
            Id = g.Id,
            StudentId = g.StudentId,
            StudentName = g.Student?.Name ?? "N/A",
            SubjectId = g.SubjectId,
            SubjectName = g.Subject?.SubjectName ?? "N/A",
            ExamId = g.ExamId,
            WrittenScore = g.WrittenScore,
            PracticalScore = g.PracticalScore,
            TotalScore = g.TotalScore,
            AffectsFailure = g.AffectsFailure,
            Status = g.TotalScore >= 50 ? "ناجح" : "راسب"
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateGradeDto dto)
    {
        var grade = new Grade
        {
            StudentId = dto.StudentId,
            SubjectId = dto.SubjectId,
            ExamId = dto.ExamId,
            WrittenScore = dto.WrittenScore,
            PracticalScore = dto.PracticalScore,
            TotalScore = dto.WrittenScore + dto.PracticalScore,
            AffectsFailure = dto.AffectsFailure
        };

        _context.Grades.Add(grade);
        await _context.SaveChangesAsync();

        // Reload with includes
        var saved = await _context.Grades
            .Include(g => g.Student)
            .Include(g => g.Subject)
            .FirstAsync(g => g.Id == grade.Id);

        return CreatedAtAction(nameof(GetById), new { id = grade.Id }, new GradeDto
        {
            Id = saved.Id,
            StudentId = saved.StudentId,
            StudentName = saved.Student?.Name ?? "N/A",
            SubjectId = saved.SubjectId,
            SubjectName = saved.Subject?.SubjectName ?? "N/A",
            ExamId = saved.ExamId,
            WrittenScore = saved.WrittenScore,
            PracticalScore = saved.PracticalScore,
            TotalScore = saved.TotalScore,
            AffectsFailure = saved.AffectsFailure,
            Status = saved.TotalScore >= 50 ? "ناجح" : "راسب"
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateGradeDto dto)
    {
        var grade = await _context.Grades.FindAsync(id);
        if (grade == null) return NotFound();

        grade.StudentId = dto.StudentId;
        grade.SubjectId = dto.SubjectId;
        grade.ExamId = dto.ExamId;
        grade.WrittenScore = dto.WrittenScore;
        grade.PracticalScore = dto.PracticalScore;
        grade.TotalScore = dto.WrittenScore + dto.PracticalScore;
        grade.AffectsFailure = dto.AffectsFailure;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var grade = await _context.Grades.FindAsync(id);
        if (grade == null) return NotFound();

        _context.Grades.Remove(grade);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // Get grades for a specific student
    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetByStudent(int studentId)
    {
        var grades = await _context.Grades
            .Include(g => g.Subject)
            .Where(g => g.StudentId == studentId)
            .ToListAsync();

        var dtos = grades.Select(g => new GradeDto
        {
            Id = g.Id,
            StudentId = g.StudentId,
            StudentName = "",
            SubjectId = g.SubjectId,
            SubjectName = g.Subject?.SubjectName ?? "N/A",
            ExamId = g.ExamId,
            WrittenScore = g.WrittenScore,
            PracticalScore = g.PracticalScore,
            TotalScore = g.TotalScore,
            AffectsFailure = g.AffectsFailure,
            Status = g.TotalScore >= 50 ? "ناجح" : "راسب"
        });

        return Ok(dtos);
    }

    [HttpPost("bulk")]
    public async Task<IActionResult> BulkSave(List<CreateGradeDto> dtos)
    {
        foreach (var dto in dtos)
        {
            var existing = await _context.Grades
                .FirstOrDefaultAsync(g => g.StudentId == dto.StudentId && g.SubjectId == dto.SubjectId && g.ExamId == dto.ExamId);

            if (existing != null)
            {
                existing.WrittenScore = dto.WrittenScore;
                existing.PracticalScore = dto.PracticalScore;
                existing.TotalScore = dto.WrittenScore + dto.PracticalScore;
                existing.AffectsFailure = dto.AffectsFailure;
            }
            else
            {
                _context.Grades.Add(new Grade
                {
                    StudentId = dto.StudentId,
                    SubjectId = dto.SubjectId,
                    ExamId = dto.ExamId,
                    WrittenScore = dto.WrittenScore,
                    PracticalScore = dto.PracticalScore,
                    TotalScore = dto.WrittenScore + dto.PracticalScore,
                    AffectsFailure = dto.AffectsFailure
                });
            }
        }

        await _context.SaveChangesAsync();
        return Ok();
    }
}
