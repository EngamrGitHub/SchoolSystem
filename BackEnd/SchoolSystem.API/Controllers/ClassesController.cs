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
public class ClassesController : ControllerBase
{
    private readonly IGenericService<Class> _service;
    private readonly IMapper _mapper;

    public ClassesController(IGenericService<Class> service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var classes = await _service.GetAllAsync();
        var classDtos = _mapper.Map<IEnumerable<ClassDto>>(classes);
        return Ok(classDtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var @class = await _service.GetByIdAsync(id);
        if (@class == null) return NotFound();

        var classDto = _mapper.Map<ClassDto>(@class);
        return Ok(classDto);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateClassDto dto)
    {
        var @class = _mapper.Map<Class>(dto);
        await _service.AddAsync(@class);
        
        var classDto = _mapper.Map<ClassDto>(@class);
        return CreatedAtAction(nameof(GetById), new { id = @class.Id }, classDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateClassDto dto)
    {
        var @class = await _service.GetByIdAsync(id);
        if (@class == null) return NotFound();

        _mapper.Map(dto, @class);
        await _service.UpdateAsync(@class);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var @class = await _service.GetByIdAsync(id);
        if (@class == null) return NotFound();

        await _service.DeleteAsync(@class);
        return NoContent();
    }
}
