namespace SchoolSystem.API.Controllers;

using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolSystem.Application.DTOs;
using SchoolSystem.Application.Interfaces;
using SchoolSystem.Core.Entities;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly IGenericService<Student> _service;
    private readonly IMapper _mapper;
    private readonly SchoolSystem.Infrastructure.Data.ApplicationDbContext _context;

    public StudentsController(IGenericService<Student> service, IMapper mapper, SchoolSystem.Infrastructure.Data.ApplicationDbContext context)
    {
        _service = service;
        _mapper = mapper;
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await _service.GetAllAsync();
        var studentDtos = _mapper.Map<IEnumerable<StudentDto>>(students);
        return Ok(studentDtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _service.GetByIdAsync(id);
        if (student == null) return NotFound();

        var studentDto = _mapper.Map<StudentDto>(student);
        return Ok(studentDto);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateStudentDto dto)
    {
        var student = _mapper.Map<Student>(dto);
        await _service.AddAsync(student);

        if (dto.SectionId.HasValue)
        {
            var currentYear = await _context.AcademicYears
                .OrderByDescending(y => y.StartDate)
                .FirstOrDefaultAsync();

            if (currentYear != null)
            {
                var enrollment = new Enrollment
                {
                    StudentId = student.Id,
                    SectionId = dto.SectionId.Value,
                    YearId = currentYear.Id,
                    EnrollDate = DateTime.Now,
                    Status = "Active"
                };
                _context.Enrollments.Add(enrollment);
                await _context.SaveChangesAsync();
            }
        }
        
        var studentDto = _mapper.Map<StudentDto>(student);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, studentDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateStudentDto dto)
    {
        var student = await _service.GetByIdAsync(id);
        if (student == null) return NotFound();

        _mapper.Map(dto, student);
        await _service.UpdateAsync(student);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _service.GetByIdAsync(id);
        if (student == null) return NotFound();

        await _service.DeleteAsync(student);
        return NoContent();
    }
}
