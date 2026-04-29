namespace SchoolSystem.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Application.Interfaces;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BaseController<T> : ControllerBase where T : class
{
    protected readonly IGenericService<T> _service;

    public BaseController(IGenericService<T> service)
    {
        _service = service;
    }

    [HttpGet]
    public virtual async Task<IActionResult> GetAll()
    {
        var entities = await _service.GetAllAsync();
        return Ok(entities);
    }

    [HttpGet("{id}")]
    public virtual async Task<IActionResult> GetById(int id)
    {
        var entity = await _service.GetByIdAsync(id);
        if (entity == null)
            return NotFound();
        return Ok(entity);
    }

    [HttpPost]
    public virtual async Task<IActionResult> Add(T entity)
    {
        var createdEntity = await _service.AddAsync(entity);
        return Ok(createdEntity);
    }

    [HttpPut("{id}")]
    public virtual async Task<IActionResult> Update(int id, T entity)
    {
        await _service.UpdateAsync(entity);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public virtual async Task<IActionResult> Delete(int id)
    {
        var entity = await _service.GetByIdAsync(id);
        if (entity == null)
            return NotFound();

        await _service.DeleteAsync(entity);
        return NoContent();
    }
}
