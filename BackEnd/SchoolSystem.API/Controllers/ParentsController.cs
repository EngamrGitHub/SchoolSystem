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
public class ParentsController : ControllerBase
{
    private readonly IGenericService<Parent> _service;
    private readonly IMapper _mapper;

    public ParentsController(IGenericService<Parent> service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var parents = await _service.GetAllAsync();
        var parentDtos = _mapper.Map<IEnumerable<ParentDto>>(parents);
        return Ok(parentDtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var parent = await _service.GetByIdAsync(id);
        if (parent == null) return NotFound();

        var parentDto = _mapper.Map<ParentDto>(parent);
        return Ok(parentDto);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateParentDto dto)
    {
        var parent = _mapper.Map<Parent>(dto);
        await _service.AddAsync(parent);
        
        var parentDto = _mapper.Map<ParentDto>(parent);
        return CreatedAtAction(nameof(GetById), new { id = parent.Id }, parentDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateParentDto dto)
    {
        var parent = await _service.GetByIdAsync(id);
        if (parent == null) return NotFound();

        _mapper.Map(dto, parent);
        await _service.UpdateAsync(parent);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var parent = await _service.GetByIdAsync(id);
        if (parent == null) return NotFound();

        await _service.DeleteAsync(parent);
        return NoContent();
    }
}
