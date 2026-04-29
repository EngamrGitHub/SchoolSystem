using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Application.DTOs;
using SchoolSystem.Application.Interfaces;
using SchoolSystem.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SchoolSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TeachersController : ControllerBase
{
    private readonly IGenericService<Teacher> _service;
    private readonly IMapper _mapper;

    public TeachersController(IGenericService<Teacher> service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var teachers = await _service.GetAllAsync();
        var teacherDtos = _mapper.Map<IEnumerable<TeacherDto>>(teachers);
        return Ok(teacherDtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var teacher = await _service.GetByIdAsync(id);
        if (teacher == null) return NotFound();

        var teacherDto = _mapper.Map<TeacherDto>(teacher);
        return Ok(teacherDto);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTeacherDto dto)
    {
        var teacher = _mapper.Map<Teacher>(dto);
        await _service.AddAsync(teacher);
        
        var teacherDto = _mapper.Map<TeacherDto>(teacher);
        return CreatedAtAction(nameof(GetById), new { id = teacher.Id }, teacherDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateTeacherDto dto)
    {
        var teacher = await _service.GetByIdAsync(id);
        if (teacher == null) return NotFound();

        _mapper.Map(dto, teacher);
        await _service.UpdateAsync(teacher);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var teacher = await _service.GetByIdAsync(id);
        if (teacher == null) return NotFound();

        await _service.DeleteAsync(teacher);
        return NoContent();
    }
}
