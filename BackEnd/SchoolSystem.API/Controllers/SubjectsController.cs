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
public class SubjectsController : ControllerBase
{
    private readonly IGenericService<Subject> _service;
    private readonly IMapper _mapper;

    public SubjectsController(IGenericService<Subject> service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var subjects = await _service.GetAllAsync();
        var subjectDtos = _mapper.Map<IEnumerable<SubjectDto>>(subjects);
        return Ok(subjectDtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var subject = await _service.GetByIdAsync(id);
        if (subject == null) return NotFound();

        var subjectDto = _mapper.Map<SubjectDto>(subject);
        return Ok(subjectDto);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateSubjectDto dto)
    {
        var subject = _mapper.Map<Subject>(dto);
        await _service.AddAsync(subject);
        
        var subjectDto = _mapper.Map<SubjectDto>(subject);
        return CreatedAtAction(nameof(GetById), new { id = subject.Id }, subjectDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateSubjectDto dto)
    {
        var subject = await _service.GetByIdAsync(id);
        if (subject == null) return NotFound();

        _mapper.Map(dto, subject);
        await _service.UpdateAsync(subject);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var subject = await _service.GetByIdAsync(id);
        if (subject == null) return NotFound();

        await _service.DeleteAsync(subject);
        return NoContent();
    }
}
